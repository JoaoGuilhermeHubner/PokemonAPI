namespace PokemonTCGApi.Application.DTOs.Response
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public LoginResponse(  string token, string name,string username, string email)
        {
            Token = token;
            Name = name;
            Username = username;
            Email = email;
        }


    }
    
}
