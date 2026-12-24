using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VarnaiOne.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "audit");

            migrationBuilder.EnsureSchema(
                name: "home");

            migrationBuilder.EnsureSchema(
                name: "wealth");

            migrationBuilder.EnsureSchema(
                name: "family");

            migrationBuilder.EnsureSchema(
                name: "directory");

            migrationBuilder.EnsureSchema(
                name: "nutri");

            migrationBuilder.EnsureSchema(
                name: "alerts");

            migrationBuilder.EnsureSchema(
                name: "loans");

            migrationBuilder.EnsureSchema(
                name: "finance");

            migrationBuilder.EnsureSchema(
                name: "property");

            migrationBuilder.EnsureSchema(
                name: "vehicles");

            migrationBuilder.EnsureSchema(
                name: "memories");

            migrationBuilder.EnsureSchema(
                name: "insurance");

            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                schema: "audit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    EntityId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    HttpMethod = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    RequestPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CorrelationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChangedFieldsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    AlternatePhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(2,1)", precision: 2, scale: 1, nullable: true),
                    IsPreferred = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DevicePushTokens",
                schema: "alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DevicePlatform = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FcmToken = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    DeviceName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevicePushTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DietaryGuidelines",
                schema: "nutri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KeyTakeaways = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DietaryGuidelines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ElectricityBills",
                schema: "home",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BillingYear = table.Column<int>(type: "int", nullable: false),
                    BillingMonth = table.Column<int>(type: "int", nullable: false),
                    ConsumerNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    UnitsConsumed = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BillAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    ElectricalMaintenanceCost = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PaidDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElectricityBills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseTypes",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    UsageCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IconName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    ColorHex = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KitchenInwardGroceries",
                schema: "nutri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FarmSourceModule = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EstimatedCost = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitchenInwardGroceries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LendTransactions",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PersonPhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PrincipalAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    InterestRatePercent = table.Column<decimal>(type: "decimal(6,3)", precision: 6, scale: 3, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LendTransactions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                schema: "family",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BloodGroup = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Properties",
                schema: "property",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    PropertyType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AreaSqFt = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    SurveyOrPlotNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    CurrentEstimatedValue = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: true),
                    OwnershipNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PropertyTaxDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AnnualPropertyTax = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                schema: "memories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    BudgetAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    ActualSpentAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    ItineraryNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedExpenseNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CoverPhotoUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WeeklyMealPlanItems",
                schema: "nutri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DayIndex = table.Column<int>(type: "int", nullable: false),
                    MealType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MealOrder = table.Column<int>(type: "int", nullable: false),
                    TimeWindow = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MenuTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DetailedDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PrimaryGrainOrMillet = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KeeraiOrVegType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProteinSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsVegetarian = table.Column<bool>(type: "bit", nullable: false),
                    PrepInstructions = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    IsCollagenRich = table.Column<bool>(type: "bit", nullable: false),
                    IsVitaminCRich = table.Column<bool>(type: "bit", nullable: false),
                    CollagenVitCTag = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyMealPlanItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appliances",
                schema: "home",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModelNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    RoomLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    WarrantyExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    LastServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NextElectricalServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ServiceProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InvoiceUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appliances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appliances_Contacts_ServiceProviderId",
                        column: x => x.ServiceProviderId,
                        principalSchema: "directory",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolarLogs",
                schema: "home",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogDate = table.Column<DateOnly>(type: "date", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    UnitsGeneratedKwh = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    UnitsExportedKwh = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    InverterStatus = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    MaintenanceCost = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    TechnicianContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NextServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolarLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolarLogs_Contacts_TechnicianContactId",
                        column: x => x.TechnicianContactId,
                        principalSchema: "directory",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonthlyBudgets",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    ExpenseTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PlannedAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    AlertThresholdPercent = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyBudgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonthlyBudgets_ExpenseTypes_ExpenseTypeId",
                        column: x => x.ExpenseTypeId,
                        principalSchema: "finance",
                        principalTable: "ExpenseTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LendRepayments",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LendTransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PaymentMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LendRepayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LendRepayments_LendTransactions_LendTransactionId",
                        column: x => x.LendTransactionId,
                        principalSchema: "finance",
                        principalTable: "LendTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankAccounts",
                schema: "wealth",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FamilyMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    AccountType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    AccountNumberLast4 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Ifsc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Branch = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: true),
                    CustomerId = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    NomineeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CurrentBalance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAccounts_Members_FamilyMemberId",
                        column: x => x.FamilyMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BodyMetrics",
                schema: "family",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    WeightKg = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    HeightCm = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Bmi = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    NextCheckupDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodyMetrics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BodyMetrics_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Careers",
                schema: "family",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CompanyOrBusinessName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsCurrent = table.Column<bool>(type: "bit", nullable: false),
                    CompensationNotes = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Careers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Careers_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Education",
                schema: "family",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstitutionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GradeOrProgram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AcademicYear = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RollNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TeacherContactName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    TeacherContactPhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ExamScheduleJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TermFeeDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    TermFeeAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    ReportCardSummary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Extracurriculars = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Education", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Education_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpenseTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FrequencyType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaymentMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expenses_ExpenseTypes_ExpenseTypeId",
                        column: x => x.ExpenseTypeId,
                        principalSchema: "finance",
                        principalTable: "ExpenseTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Expenses_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthProfiles",
                schema: "family",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Allergies = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChronicConditions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Medications = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    PrimaryDoctorName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PrimaryDoctorPhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    DoctorNotes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    EmergencyNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthProfiles_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImportantDates",
                schema: "alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RemindBeforeDays = table.Column<int>(type: "int", nullable: false),
                    IsRecurringYearly = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportantDates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportantDates_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Investments",
                schema: "wealth",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FamilyMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InstitutionOrPlatform = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    FolioOrAccountRef = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    InvestedAmount = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    CurrentValue = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    InterestRatePercent = table.Column<decimal>(type: "decimal(6,3)", precision: 6, scale: 3, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MaturityDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NomineeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Investments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Investments_Members_FamilyMemberId",
                        column: x => x.FamilyMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LoanAccounts",
                schema: "loans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FamilyMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LoanType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LenderName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    AccountNumberLast4 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    PrincipalAmount = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    InterestRatePercent = table.Column<decimal>(type: "decimal(6,3)", precision: 6, scale: 3, nullable: false),
                    InterestType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenureMonths = table.Column<int>(type: "int", nullable: false),
                    EmiAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    EmiDueDay = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OutstandingBalance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanAccounts_Members_FamilyMemberId",
                        column: x => x.FamilyMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberNutritionProfiles",
                schema: "nutri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DailyActivityLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CookedRicePortion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MilletDosaCount = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    CookedChickenGrams = table.Column<int>(type: "int", nullable: false),
                    CookedFishGrams = table.Column<int>(type: "int", nullable: false),
                    CookedMuttonGrams = table.Column<int>(type: "int", nullable: false),
                    CurdGrams = table.Column<int>(type: "int", nullable: false),
                    DailyCalorieTarget = table.Column<int>(type: "int", nullable: true),
                    DailyProteinTargetGrams = table.Column<int>(type: "int", nullable: true),
                    DailyWaterTargetLiters = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: true),
                    DietaryNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsCalorieRestricted = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberNutritionProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberNutritionProfiles_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Policies",
                schema: "insurance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    PolicyNumber = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    PolicyNumberLast4 = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    InsuredMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomineeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    SumAssured = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    PremiumAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PaymentFrequency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RenewalDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AgentContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DocumentUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Policies_Contacts_AgentContactId",
                        column: x => x.AgentContactId,
                        principalSchema: "directory",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Policies_Members_InsuredMemberId",
                        column: x => x.InsuredMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reminders",
                schema: "alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TargetDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RemindBeforeDays = table.Column<int>(type: "int", nullable: false),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    RecurrenceInterval = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SourceModule = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    SourceEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastNotifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reminders_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    YearOfManufacture = table.Column<int>(type: "int", nullable: true),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PrimaryOwnerMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    EstimatedResalePrice = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    CurrentOdometerKm = table.Column<int>(type: "int", nullable: true),
                    InsuranceExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PucExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NextServiceDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NextServiceDueKm = table.Column<int>(type: "int", nullable: true),
                    FuelType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Members_PrimaryOwnerMemberId",
                        column: x => x.PrimaryOwnerMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Leases",
                schema: "property",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TenantPhone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    TenantIdRef = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    LeaseStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    LeaseEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    SecurityDeposit = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    MonthlyRent = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    RentDueDay = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Leases_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "property",
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemoryItems",
                schema: "memories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemoryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AlbumUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemoryItems_Trips_TripId",
                        column: x => x.TripId,
                        principalSchema: "memories",
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DailyNutritionLogs",
                schema: "nutri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MealType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MealPlanItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FoodDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Calories = table.Column<int>(type: "int", nullable: true),
                    ProteinGrams = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: true),
                    CarbsGrams = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: true),
                    FatGrams = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: true),
                    FiberGrams = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: true),
                    WaterMl = table.Column<int>(type: "int", nullable: true),
                    WasFollowedPlan = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyNutritionLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyNutritionLogs_Members_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyNutritionLogs_WeeklyMealPlanItems_MealPlanItemId",
                        column: x => x.MealPlanItemId,
                        principalSchema: "nutri",
                        principalTable: "WeeklyMealPlanItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplianceServiceLogs",
                schema: "home",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplianceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    ServiceProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NextServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplianceServiceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplianceServiceLogs_Appliances_ApplianceId",
                        column: x => x.ApplianceId,
                        principalSchema: "home",
                        principalTable: "Appliances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplianceServiceLogs_Contacts_ServiceProviderId",
                        column: x => x.ServiceProviderId,
                        principalSchema: "directory",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Purchases",
                schema: "finance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PurchaseChannel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StoreOrPlatform = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PaymentMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PurchasedByMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnWindowDate = table.Column<DateOnly>(type: "date", nullable: true),
                    WarrantyExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    InvoiceUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LinkedApplianceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Purchases_Appliances_LinkedApplianceId",
                        column: x => x.LinkedApplianceId,
                        principalSchema: "home",
                        principalTable: "Appliances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Purchases_Members_PurchasedByMemberId",
                        column: x => x.PurchasedByMemberId,
                        principalSchema: "family",
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmiPayments",
                schema: "loans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoanAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstallmentNumber = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EmiAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PrincipalComponent = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    InterestComponent = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PaidDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    PrepaymentAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaymentReference = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmiPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmiPayments_LoanAccounts_LoanAccountId",
                        column: x => x.LoanAccountId,
                        principalSchema: "loans",
                        principalTable: "LoanAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoldLoanDetails",
                schema: "loans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoanAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PledgedGoldWeightGrams = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    GoldPurity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ItemDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    ValuationAmount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    InterestPaymentFrequency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RenewalOrMaturityDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoldLoanDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoldLoanDetails_LoanAccounts_LoanAccountId",
                        column: x => x.LoanAccountId,
                        principalSchema: "loans",
                        principalTable: "LoanAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceLogs",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ServiceType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OdometerKm = table.Column<int>(type: "int", nullable: true),
                    Cost = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    ServiceProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NextDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    InvoiceUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceLogs_Contacts_ServiceProviderId",
                        column: x => x.ServiceProviderId,
                        principalSchema: "directory",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceLogs_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "vehicles",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentAndExpenseLogs",
                schema: "property",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BillingYear = table.Column<int>(type: "int", nullable: true),
                    BillingMonth = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FamilyId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentAndExpenseLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentAndExpenseLogs_Leases_LeaseId",
                        column: x => x.LeaseId,
                        principalSchema: "property",
                        principalTable: "Leases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentAndExpenseLogs_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "property",
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_FamilyId_IsDeleted",
                schema: "audit",
                table: "ActivityLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_FamilyId_Module_Action",
                schema: "audit",
                table: "ActivityLogs",
                columns: new[] { "FamilyId", "Module", "Action" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_FamilyId_OccurredAtUtc",
                schema: "audit",
                table: "ActivityLogs",
                columns: new[] { "FamilyId", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Appliances_FamilyId_IsDeleted",
                schema: "home",
                table: "Appliances",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Appliances_ServiceProviderId",
                schema: "home",
                table: "Appliances",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplianceServiceLogs_ApplianceId",
                schema: "home",
                table: "ApplianceServiceLogs",
                column: "ApplianceId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplianceServiceLogs_FamilyId_IsDeleted",
                schema: "home",
                table: "ApplianceServiceLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplianceServiceLogs_ServiceProviderId",
                schema: "home",
                table: "ApplianceServiceLogs",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_FamilyId_IsDeleted",
                schema: "wealth",
                table: "BankAccounts",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_FamilyMemberId",
                schema: "wealth",
                table: "BankAccounts",
                column: "FamilyMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_BodyMetrics_FamilyId_IsDeleted",
                schema: "family",
                table: "BodyMetrics",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_BodyMetrics_FamilyId_MemberId_RecordedDate",
                schema: "family",
                table: "BodyMetrics",
                columns: new[] { "FamilyId", "MemberId", "RecordedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_BodyMetrics_MemberId",
                schema: "family",
                table: "BodyMetrics",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Careers_FamilyId_IsDeleted",
                schema: "family",
                table: "Careers",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Careers_MemberId",
                schema: "family",
                table: "Careers",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_FamilyId_IsDeleted",
                schema: "directory",
                table: "Contacts",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_FamilyId_Role_IsPreferred",
                schema: "directory",
                table: "Contacts",
                columns: new[] { "FamilyId", "Role", "IsPreferred" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyNutritionLogs_FamilyId_IsDeleted",
                schema: "nutri",
                table: "DailyNutritionLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyNutritionLogs_FamilyId_MemberId_LogDate",
                schema: "nutri",
                table: "DailyNutritionLogs",
                columns: new[] { "FamilyId", "MemberId", "LogDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyNutritionLogs_MealPlanItemId",
                schema: "nutri",
                table: "DailyNutritionLogs",
                column: "MealPlanItemId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyNutritionLogs_MemberId",
                schema: "nutri",
                table: "DailyNutritionLogs",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_DevicePushTokens_FamilyId_IsDeleted",
                schema: "alerts",
                table: "DevicePushTokens",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_DevicePushTokens_FamilyId_UserId_IsActive",
                schema: "alerts",
                table: "DevicePushTokens",
                columns: new[] { "FamilyId", "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_DietaryGuidelines_FamilyId_IsDeleted",
                schema: "nutri",
                table: "DietaryGuidelines",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Education_FamilyId_IsDeleted",
                schema: "family",
                table: "Education",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Education_MemberId",
                schema: "family",
                table: "Education",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ElectricityBills_FamilyId_BillingYear_BillingMonth",
                schema: "home",
                table: "ElectricityBills",
                columns: new[] { "FamilyId", "BillingYear", "BillingMonth" });

            migrationBuilder.CreateIndex(
                name: "IX_ElectricityBills_FamilyId_IsDeleted",
                schema: "home",
                table: "ElectricityBills",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_EmiPayments_FamilyId_DueDate_Status",
                schema: "loans",
                table: "EmiPayments",
                columns: new[] { "FamilyId", "DueDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmiPayments_FamilyId_IsDeleted",
                schema: "loans",
                table: "EmiPayments",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_EmiPayments_LoanAccountId",
                schema: "loans",
                table: "EmiPayments",
                column: "LoanAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_ExpenseTypeId",
                schema: "finance",
                table: "Expenses",
                column: "ExpenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_FamilyId_ExpenseDate",
                schema: "finance",
                table: "Expenses",
                columns: new[] { "FamilyId", "ExpenseDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_FamilyId_IsDeleted",
                schema: "finance",
                table: "Expenses",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_MemberId",
                schema: "finance",
                table: "Expenses",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseTypes_FamilyId_IsActive_UsageCount",
                schema: "finance",
                table: "ExpenseTypes",
                columns: new[] { "FamilyId", "IsActive", "UsageCount" });

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseTypes_FamilyId_IsDeleted",
                schema: "finance",
                table: "ExpenseTypes",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseTypes_FamilyId_NormalizedName",
                schema: "finance",
                table: "ExpenseTypes",
                columns: new[] { "FamilyId", "NormalizedName" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_GoldLoanDetails_FamilyId_IsDeleted",
                schema: "loans",
                table: "GoldLoanDetails",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_GoldLoanDetails_FamilyId_LoanAccountId",
                schema: "loans",
                table: "GoldLoanDetails",
                columns: new[] { "FamilyId", "LoanAccountId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_GoldLoanDetails_LoanAccountId",
                schema: "loans",
                table: "GoldLoanDetails",
                column: "LoanAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HealthProfiles_FamilyId_IsDeleted",
                schema: "family",
                table: "HealthProfiles",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_HealthProfiles_FamilyId_MemberId",
                schema: "family",
                table: "HealthProfiles",
                columns: new[] { "FamilyId", "MemberId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HealthProfiles_MemberId",
                schema: "family",
                table: "HealthProfiles",
                column: "MemberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImportantDates_FamilyId_EventDate",
                schema: "alerts",
                table: "ImportantDates",
                columns: new[] { "FamilyId", "EventDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportantDates_FamilyId_IsDeleted",
                schema: "alerts",
                table: "ImportantDates",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_ImportantDates_MemberId",
                schema: "alerts",
                table: "ImportantDates",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Investments_FamilyId_AssetType_MaturityDate",
                schema: "wealth",
                table: "Investments",
                columns: new[] { "FamilyId", "AssetType", "MaturityDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Investments_FamilyId_IsDeleted",
                schema: "wealth",
                table: "Investments",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Investments_FamilyMemberId",
                schema: "wealth",
                table: "Investments",
                column: "FamilyMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_KitchenInwardGroceries_FamilyId_IsDeleted",
                schema: "nutri",
                table: "KitchenInwardGroceries",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Leases_FamilyId_IsDeleted",
                schema: "property",
                table: "Leases",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Leases_PropertyId",
                schema: "property",
                table: "Leases",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_LendRepayments_FamilyId_IsDeleted",
                schema: "finance",
                table: "LendRepayments",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_LendRepayments_LendTransactionId",
                schema: "finance",
                table: "LendRepayments",
                column: "LendTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_LendTransactions_FamilyId_IsDeleted",
                schema: "finance",
                table: "LendTransactions",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_LendTransactions_FamilyId_Status_DueDate",
                schema: "finance",
                table: "LendTransactions",
                columns: new[] { "FamilyId", "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccounts_FamilyId_IsDeleted",
                schema: "loans",
                table: "LoanAccounts",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccounts_FamilyId_Status_EmiDueDay",
                schema: "loans",
                table: "LoanAccounts",
                columns: new[] { "FamilyId", "Status", "EmiDueDay" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccounts_FamilyMemberId",
                schema: "loans",
                table: "LoanAccounts",
                column: "FamilyMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_FamilyId_IsDeleted",
                schema: "vehicles",
                table: "MaintenanceLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_ServiceProviderId",
                schema: "vehicles",
                table: "MaintenanceLogs",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_VehicleId",
                schema: "vehicles",
                table: "MaintenanceLogs",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberNutritionProfiles_FamilyId_IsDeleted",
                schema: "nutri",
                table: "MemberNutritionProfiles",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberNutritionProfiles_FamilyId_MemberId",
                schema: "nutri",
                table: "MemberNutritionProfiles",
                columns: new[] { "FamilyId", "MemberId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberNutritionProfiles_MemberId",
                schema: "nutri",
                table: "MemberNutritionProfiles",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_FamilyId_IsDeleted",
                schema: "family",
                table: "Members",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MemoryItems_FamilyId_IsDeleted",
                schema: "memories",
                table: "MemoryItems",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MemoryItems_TripId",
                schema: "memories",
                table: "MemoryItems",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyBudgets_ExpenseTypeId",
                schema: "finance",
                table: "MonthlyBudgets",
                column: "ExpenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyBudgets_FamilyId_IsDeleted",
                schema: "finance",
                table: "MonthlyBudgets",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyBudgets_FamilyId_Year_Month_ExpenseTypeId",
                schema: "finance",
                table: "MonthlyBudgets",
                columns: new[] { "FamilyId", "Year", "Month", "ExpenseTypeId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_AgentContactId",
                schema: "insurance",
                table: "Policies",
                column: "AgentContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_FamilyId_IsDeleted",
                schema: "insurance",
                table: "Policies",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_FamilyId_RenewalDueDate_Status",
                schema: "insurance",
                table: "Policies",
                columns: new[] { "FamilyId", "RenewalDueDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_InsuredMemberId",
                schema: "insurance",
                table: "Policies",
                column: "InsuredMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_FamilyId_IsDeleted",
                schema: "property",
                table: "Properties",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_FamilyId_IsDeleted",
                schema: "finance",
                table: "Purchases",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_FamilyId_PurchaseDate_PurchaseChannel",
                schema: "finance",
                table: "Purchases",
                columns: new[] { "FamilyId", "PurchaseDate", "PurchaseChannel" });

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_LinkedApplianceId",
                schema: "finance",
                table: "Purchases",
                column: "LinkedApplianceId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PurchasedByMemberId",
                schema: "finance",
                table: "Purchases",
                column: "PurchasedByMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_FamilyId_IsCompleted_TargetDate",
                schema: "alerts",
                table: "Reminders",
                columns: new[] { "FamilyId", "IsCompleted", "TargetDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_FamilyId_IsDeleted",
                schema: "alerts",
                table: "Reminders",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_MemberId",
                schema: "alerts",
                table: "Reminders",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_RentAndExpenseLogs_FamilyId_IsDeleted",
                schema: "property",
                table: "RentAndExpenseLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_RentAndExpenseLogs_LeaseId",
                schema: "property",
                table: "RentAndExpenseLogs",
                column: "LeaseId");

            migrationBuilder.CreateIndex(
                name: "IX_RentAndExpenseLogs_PropertyId",
                schema: "property",
                table: "RentAndExpenseLogs",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_SolarLogs_FamilyId_IsDeleted",
                schema: "home",
                table: "SolarLogs",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_SolarLogs_FamilyId_LogDate_LogType",
                schema: "home",
                table: "SolarLogs",
                columns: new[] { "FamilyId", "LogDate", "LogType" });

            migrationBuilder.CreateIndex(
                name: "IX_SolarLogs_TechnicianContactId",
                schema: "home",
                table: "SolarLogs",
                column: "TechnicianContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_FamilyId_IsDeleted",
                schema: "memories",
                table: "Trips",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_FamilyId_IsDeleted",
                schema: "vehicles",
                table: "Vehicles",
                columns: new[] { "FamilyId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_PrimaryOwnerMemberId",
                schema: "vehicles",
                table: "Vehicles",
                column: "PrimaryOwnerMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyMealPlanItems_FamilyId_DayIndex_MealOrder",
                schema: "nutri",
                table: "WeeklyMealPlanItems",
                columns: new[] { "FamilyId", "DayIndex", "MealOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyMealPlanItems_FamilyId_IsDeleted",
                schema: "nutri",
                table: "WeeklyMealPlanItems",
                columns: new[] { "FamilyId", "IsDeleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityLogs",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "ApplianceServiceLogs",
                schema: "home");

            migrationBuilder.DropTable(
                name: "BankAccounts",
                schema: "wealth");

            migrationBuilder.DropTable(
                name: "BodyMetrics",
                schema: "family");

            migrationBuilder.DropTable(
                name: "Careers",
                schema: "family");

            migrationBuilder.DropTable(
                name: "DailyNutritionLogs",
                schema: "nutri");

            migrationBuilder.DropTable(
                name: "DevicePushTokens",
                schema: "alerts");

            migrationBuilder.DropTable(
                name: "DietaryGuidelines",
                schema: "nutri");

            migrationBuilder.DropTable(
                name: "Education",
                schema: "family");

            migrationBuilder.DropTable(
                name: "ElectricityBills",
                schema: "home");

            migrationBuilder.DropTable(
                name: "EmiPayments",
                schema: "loans");

            migrationBuilder.DropTable(
                name: "Expenses",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "GoldLoanDetails",
                schema: "loans");

            migrationBuilder.DropTable(
                name: "HealthProfiles",
                schema: "family");

            migrationBuilder.DropTable(
                name: "ImportantDates",
                schema: "alerts");

            migrationBuilder.DropTable(
                name: "Investments",
                schema: "wealth");

            migrationBuilder.DropTable(
                name: "KitchenInwardGroceries",
                schema: "nutri");

            migrationBuilder.DropTable(
                name: "LendRepayments",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "MaintenanceLogs",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "MemberNutritionProfiles",
                schema: "nutri");

            migrationBuilder.DropTable(
                name: "MemoryItems",
                schema: "memories");

            migrationBuilder.DropTable(
                name: "MonthlyBudgets",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "Policies",
                schema: "insurance");

            migrationBuilder.DropTable(
                name: "Purchases",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "Reminders",
                schema: "alerts");

            migrationBuilder.DropTable(
                name: "RentAndExpenseLogs",
                schema: "property");

            migrationBuilder.DropTable(
                name: "SolarLogs",
                schema: "home");

            migrationBuilder.DropTable(
                name: "WeeklyMealPlanItems",
                schema: "nutri");

            migrationBuilder.DropTable(
                name: "LoanAccounts",
                schema: "loans");

            migrationBuilder.DropTable(
                name: "LendTransactions",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "Vehicles",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "Trips",
                schema: "memories");

            migrationBuilder.DropTable(
                name: "ExpenseTypes",
                schema: "finance");

            migrationBuilder.DropTable(
                name: "Appliances",
                schema: "home");

            migrationBuilder.DropTable(
                name: "Leases",
                schema: "property");

            migrationBuilder.DropTable(
                name: "Members",
                schema: "family");

            migrationBuilder.DropTable(
                name: "Contacts",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "Properties",
                schema: "property");
        }
    }
}
