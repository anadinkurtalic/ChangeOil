namespace ChangeOil.Services;

/// <summary>
/// Provides the authenticated user of the current request (when there is one). Used for data tied to
/// the user and their service (e.g. an administrator only sees the data of their own service).
/// </summary>
public interface IAuthenticatedUserAccessor
{
    int? GetUserId();

    /// <summary>
    /// Returns whether the current user is authenticated and has the given role (Role claim from the JWT).
    /// </summary>
    bool IsInRole(string role);
}
