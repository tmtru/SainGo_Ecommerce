using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Token
{
    public class JwtSettings
    {

        [Required(ErrorMessage = "JWT Secret key is required.")]
        [MinLength(32, ErrorMessage = "JWT Secret key must be at least 32 characters long.")] 
        public string Secret { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Access token expiration must be at least 1 minute.")]
        public int AccessTokenExpiration { get; set; }
        public int RefreshTokenExpiration { get; set; }
    }
}
