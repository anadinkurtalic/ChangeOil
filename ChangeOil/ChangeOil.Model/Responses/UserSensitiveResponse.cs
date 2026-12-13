namespace ChangeOil.Model.Responses
{
    /// <summary>
    /// Used only internally during login (password check); never returned to the client.
    /// </summary>
    public class UserSensitiveResponse : UserResponse
    {
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
    }
}
