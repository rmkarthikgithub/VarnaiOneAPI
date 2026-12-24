namespace VarnaiOneAPI.Security;

public static class AuthPolicies
{
    public const string FamilyMemberAccess = "FamilyMemberAccess";
    public const string FamilyAdminOnly = "FamilyAdminOnly";
    public const string RequireFamilyTenant = "RequireFamilyTenant";
}

public static class CustomClaimTypes
{
    public const string UserId = "UserId";
    public const string FamilyId = "FamilyId";
    public const string AppScope = "app_scope";
}
