namespace KareerOps.CoreApi.Tenants;

public static class WorkspaceSelection
{
    public const string HeaderName = "X-KareerOps-Workspace";

    public static bool TryParse(string? value, out Guid tenantId)
        => Guid.TryParse(value, out tenantId);

    public static bool IsAbsentOrValid(string? value)
        => string.IsNullOrWhiteSpace(value) || TryParse(value, out _);
}
