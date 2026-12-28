#!/bin/bash
set -euo pipefail

# Dedicated VPS PROD2 deploy script for VarnaiOneAPI (127.0.0.1:8088) + VarnaiOne Web (one.varnai.tech)
# + VarnaiOne SQL Server database (idempotent EF Core migrations inside varnai-sqlserver).
# Does NOT overwrite existing VarnaiFresh / VarnaiERP / VarnaiAPI Nginx server blocks.

STAMP=$(date +%Y%m%d_%H%M%S)
DB_NAME="VarnaiOne"
ONE_DOMAIN="one.varnai.tech"
ONE_API_DOMAIN="one-api.varnai.tech"

# Detect SQL SA password from varnai-sqlserver container or VarnaiAPI config
SA_PASS=$(docker inspect -f '{{range .Config.Env}}{{println .}}{{end}}' varnai-sqlserver 2>/dev/null | grep -E '^(MSSQL_SA_PASSWORD|SA_PASSWORD)=' | head -n1 | cut -d= -f2- || true)
if [ -z "$SA_PASS" ]; then
    SA_PASS=$(grep -oP 'Password=\K[^;]+' /var/www/varnai-api/appsettings.Production.json 2>/dev/null | head -n1 || true)
fi

if [ -n "$SA_PASS" ]; then
    echo "=== 0. Ensuring [$DB_NAME] database & applying idempotent SQL migrations ==="
    docker exec -e SQLCMDPASSWORD="$SA_PASS" varnai-sqlserver /opt/mssql-tools18/bin/sqlcmd -S 127.0.0.1 -U sa -C -b -Q "IF DB_ID(N'$DB_NAME') IS NULL CREATE DATABASE [$DB_NAME];"

    for sql_file in \
        /root/001_InitialCreate_VarnaiOne.sql \
        /root/002_AddMonthlyBudgetItems.sql \
        /root/003_AddMonthlySubscriptions.sql \
        /root/004_AddCreditCardsAndStatements.sql \
        /root/005_AddChitFunds.sql \
        /root/006_AddChitPaymentIntervalMonths.sql \
        /root/007_AddConstructionProjects.sql \
        /root/008_AddConstructionExpensePaidBy.sql; do
        if [ -f "$sql_file" ]; then
            base_name=$(basename "$sql_file")
            echo "Applying $base_name to $DB_NAME ..."
            docker cp "$sql_file" "varnai-sqlserver:/tmp/${base_name}"
            docker exec -e SQLCMDPASSWORD="$SA_PASS" varnai-sqlserver /opt/mssql-tools18/bin/sqlcmd -S 127.0.0.1 -U sa -d "$DB_NAME" -C -I -b -i "/tmp/${base_name}"
        fi
    done
else
    echo "ERROR: Could not detect SA password for varnai-sqlserver." >&2
    exit 1
fi

if [ -f /root/varnai-one-api.tar.gz ]; then
    echo "=== 1. Deploying VarnaiOneAPI (127.0.0.1:8088) ==="
    mkdir -p /var/www/varnai-one-api
    if [ -f /var/www/varnai-one-api/appsettings.Production.json ]; then
        cp -p /var/www/varnai-one-api/appsettings.Production.json /tmp/varnaione_appsettings.Production.json.bak
    fi
    systemctl stop varnai-one-api || true
    find /var/www/varnai-one-api -maxdepth 1 \( -name "*.dll" -o -name "*.so" -o -name "*.pdb" -o -name "*.deps.json" -o -name "*.runtimeconfig.json" -o -name "VarnaiOneAPI" -o -name "appsettings.Development.json" \) -delete
    tar -xzf /root/varnai-one-api.tar.gz -C /var/www/varnai-one-api
    if [ -f /tmp/varnaione_appsettings.Production.json.bak ]; then
        mv -f /tmp/varnaione_appsettings.Production.json.bak /var/www/varnai-one-api/appsettings.Production.json
    fi
    rm -f /var/www/varnai-one-api/appsettings.Development.json
    chmod +x /var/www/varnai-one-api/VarnaiOneAPI

    echo "=== 1b. Ensuring dedicated non-root system user 'varnaione' ==="
    id -u varnaione >/dev/null 2>&1 || useradd --system --no-create-home --shell /usr/sbin/nologin varnaione
    mkdir -p /var/www/varnai-one-api/logs

    echo "=== 2. Syncing Production Config, Shared VarnaiAPI JWT Secret & AES-256-GCM Key ==="
    SA_PASS="$SA_PASS" python3 - <<'EOF'
import base64, json, os, secrets

one_path = "/var/www/varnai-one-api/appsettings.Production.json"
api_path = "/var/www/varnai-api/appsettings.Production.json"

d = {}
if os.path.exists(one_path):
    with open(one_path, "r") as f:
        d = json.load(f)

api_cfg = {}
if os.path.exists(api_path):
    with open(api_path, "r") as f:
        api_cfg = json.load(f)

sa_pass = os.environ.get("SA_PASS", "")
if sa_pass:
    d.setdefault("ConnectionStrings", {})["VarnaiOneDb"] = (
        f"Server=127.0.0.1,1433;Database=VarnaiOne;User Id=sa;Password={sa_pass};TrustServerCertificate=True;"
    )

# Mirror VarnaiAPI's exact JWT issuer/audience/signing secret so VarnaiAPI tokens validate cleanly
api_jwt = api_cfg.get("JwtSettings", {})
jwt = d.setdefault("JwtSettings", {})
jwt["ValidIssuer"] = api_jwt.get("ValidIssuer") or jwt.get("ValidIssuer") or "https://localhost:7081"
jwt["ValidAudience"] = api_jwt.get("ValidAudience") or jwt.get("ValidAudience") or "https://localhost:7081"
if api_jwt.get("Secret"):
    jwt["Secret"] = api_jwt["Secret"]
    print("Synced JwtSettings:Secret from VarnaiAPI production config.")

# Preserve existing AES-256-GCM key across deploys; generate 32-byte key once on initial setup
enc = d.setdefault("Encryption", {})
if not enc.get("KeyBase64"):
    enc["KeyBase64"] = base64.b64encode(secrets.token_bytes(32)).decode("ascii")
    print("Generated persistent 256-bit AES-GCM Encryption:KeyBase64 (initial setup).")
else:
    print("Preserved existing Encryption:KeyBase64.")

d.setdefault("Cors", {})["AllowedOrigins"] = [
    "https://one.varnai.tech",
    "https://erp.varnai.tech",
    "https://api.varnai.tech",
]

with open(one_path, "w") as f:
    json.dump(d, f, indent=2)
os.chmod(one_path, 0o600)
print("VarnaiOneAPI appsettings.Production.json written (chmod 600).")
EOF

    chown -R varnaione:varnaione /var/www/varnai-one-api
    chmod 600 /var/www/varnai-one-api/appsettings.Production.json

    cat > /etc/systemd/system/varnai-one-api.service <<'UNIT'
[Unit]
Description=VarnaiOneAPI (.NET 10 Family Wealth & Health API)
After=network.target docker.service varnai-api.service

[Service]
WorkingDirectory=/var/www/varnai-one-api
ExecStart=/var/www/varnai-one-api/VarnaiOneAPI --urls http://127.0.0.1:8088
Restart=always
RestartSec=5
KillSignal=SIGINT
SyslogIdentifier=varnai-one-api
User=varnaione
Group=varnaione
NoNewPrivileges=true
PrivateTmp=true
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
UNIT

    systemctl daemon-reload
    systemctl enable varnai-one-api
    systemctl restart varnai-one-api
fi

if [ -f /root/varnai-one.tar.gz ]; then
    echo "=== 3. Deploying VarnaiOne Web (atomic symlink swap) ==="
    ONE_RELEASE_DIR="/var/www/releases/one_${STAMP}"
    mkdir -p "$ONE_RELEASE_DIR"
    tar -xzf /root/varnai-one.tar.gz -C "$ONE_RELEASE_DIR"
    touch "$ONE_RELEASE_DIR"
    chmod -R a+rX "$ONE_RELEASE_DIR"
    if [ -d /var/www/varnai-one ] && [ ! -L /var/www/varnai-one ]; then
        rm -rf /var/www/varnai-one
    fi
    ln -sfn "$ONE_RELEASE_DIR" /var/www/varnai-one
    ls -1d /var/www/releases/one_* 2>/dev/null | sort -r | tail -n +4 | xargs -r rm -rf
fi

echo "=== 4. Configuring Isolated Nginx Server Blocks for $ONE_DOMAIN & $ONE_API_DOMAIN ==="
mkdir -p /etc/nginx/snippets
cat > /etc/nginx/snippets/varnai-one-csp.conf <<'CSP'
add_header Content-Security-Policy "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-eval' 'wasm-unsafe-eval' https://www.gstatic.com; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; font-src 'self' https://fonts.gstatic.com data:; img-src 'self' data: blob: https:; connect-src 'self' https://api.varnai.tech https://one-api.varnai.tech https://fonts.googleapis.com https://fonts.gstatic.com https://www.gstatic.com; worker-src 'self' blob:; frame-ancestors 'none'; base-uri 'self'; object-src 'none';" always;
CSP

cat > /etc/nginx/sites-available/varnai-one <<NGINX
server {
    listen 80;
    server_name $ONE_DOMAIN;

    root /var/www/varnai-one;
    index index.html;
    include /etc/nginx/snippets/varnai-app-security.conf;
    include /etc/nginx/snippets/varnai-one-csp.conf;

    location ~ /\\. {
        deny all;
        return 404;
    }

    location ~* \\.(zip|tar\\.gz|gz|bak|sql|sh|ps1|config|md|yml|yaml|env|log)$ {
        deny all;
        return 404;
    }

    location ~* ^/(index\\.html|flutter_bootstrap\\.js|flutter_service_worker\\.js|flutter\\.js|main\\.dart\\.js|.*\\.part\\.js|version\\.json|manifest\\.json)$ {
        include /etc/nginx/snippets/varnai-app-security.conf;
        include /etc/nginx/snippets/varnai-one-csp.conf;
        add_header Cache-Control "no-cache, no-store, must-revalidate" always;
        add_header Pragma "no-cache" always;
        add_header Expires "0" always;
        try_files \$uri =404;
    }

    location ~* ^/assets/fonts/ {
        include /etc/nginx/snippets/varnai-app-security.conf;
        include /etc/nginx/snippets/varnai-one-csp.conf;
        add_header Cache-Control "no-cache, must-revalidate" always;
        try_files \$uri =404;
    }

    location ~* ^/(canvaskit|assets|icons)/ {
        include /etc/nginx/snippets/varnai-app-security.conf;
        include /etc/nginx/snippets/varnai-one-csp.conf;
        expires 30d;
        add_header Cache-Control "public, immutable" always;
        try_files \$uri =404;
    }

    location / {
        try_files \$uri \$uri/ /index.html;
    }
}

server {
    listen 80;
    server_name $ONE_API_DOMAIN;

    client_max_body_size 10M;
    include /etc/nginx/snippets/varnai-app-security.conf;

    location / {
        limit_req zone=varnai_api burst=40 nodelay;
        proxy_pass http://127.0.0.1:8088;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
        proxy_cache_bypass \$http_upgrade;
    }
}
NGINX

ln -sf /etc/nginx/sites-available/varnai-one /etc/nginx/sites-enabled/varnai-one
nginx -t
systemctl reload nginx

if command -v certbot >/dev/null 2>&1; then
    echo "=== 4b. Ensuring HTTPS SSL certificates for $ONE_DOMAIN & $ONE_API_DOMAIN ==="
    certbot --nginx -d "$ONE_DOMAIN" -d "$ONE_API_DOMAIN" --non-interactive --agree-tos --register-unsafely-without-email --redirect || true
    systemctl reload nginx
fi

echo "=== 5. Verifying VarnaiOneAPI, VarnaiOne Web & SQL Tables ==="
sleep 3
systemctl is-active varnai-one-api varnai-api nginx
curl -fsS http://127.0.0.1:8088/health
echo ""
test -f /var/www/varnai-one/index.html
docker exec -e SQLCMDPASSWORD="$SA_PASS" varnai-sqlserver /opt/mssql-tools18/bin/sqlcmd -S 127.0.0.1 -U sa -d "$DB_NAME" -C -Q "SELECT s.name AS [Schema], COUNT(*) AS [Tables] FROM sys.tables t JOIN sys.schemas s ON t.schema_id = s.schema_id WHERE t.name <> '__EFMigrationsHistory' GROUP BY s.name ORDER BY s.name;" -W
ls -l /var/www/varnai-one
echo "=== DONE: VarnaiOneAPI (127.0.0.1:8088) & VarnaiOne Web ($ONE_DOMAIN) deployed! ==="
