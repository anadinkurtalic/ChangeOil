namespace ChangeOil.Model.Access
{
    /// <summary>
    /// Names of the user roles in the system:
    /// Admin manages the whole platform (reference data, workshops) in the desktop application,
    /// Workshop is an employee of one workshop who manages its appointments, repairs and fleet in the desktop application,
    /// Client is a vehicle owner who uses the mobile application.
    /// </summary>
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Workshop = "Workshop";
        public const string Client = "Client";
    }
}
