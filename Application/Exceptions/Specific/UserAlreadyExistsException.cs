namespace PokemonTCGApi.Application.Exceptions.Specific
{
    public class UserAlreadyExistsException : Exception
    {
        public UserAlreadyExistsException() : base("Usuario ja existe.")
        {
        }
      
    }
}
