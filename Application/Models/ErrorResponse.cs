using System.Globalization;

namespace PokemonTCGApi.Application.Models
{
    public class ErrorResponse
    {
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public string Details { get; set; }
    

    
    
        public ErrorResponse(string statusCode, string message, string details)
        {
            StatusCode = statusCode;
            Message = message;
            Details = details;
        }



    }
}
