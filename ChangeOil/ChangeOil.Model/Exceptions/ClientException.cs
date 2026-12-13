namespace ChangeOil.Model.Exceptions
{
    /// <summary>
    /// A business rule violation or user error (e.g. username already taken). The WebAPI <c>ExceptionFilter</c>
    /// turns it into HTTP 400 with a JSON body: <c>{ "message": "...", "errors": { "clientError": ["..."] } }</c>.
    /// </summary>
    public class ClientException : Exception
    {
        public ClientException(string message) : base(message)
        {
        }

        public ClientException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
