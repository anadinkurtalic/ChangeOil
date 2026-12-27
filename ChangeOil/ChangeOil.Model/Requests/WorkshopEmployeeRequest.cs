namespace ChangeOil.Model.Requests
{
    /// <summary>
    /// The account of the workshop employee, created together with a new workshop.
    /// </summary>
    public class WorkshopEmployeeRequest
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
