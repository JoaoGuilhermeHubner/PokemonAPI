namespace PokemonTCGApi.Application.Exceptions.Specific
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException() : base("Usuario nao encontrado.")
        {
        }
        public UserNotFoundException(string message) : base(message)
        {
        }
    }
}
