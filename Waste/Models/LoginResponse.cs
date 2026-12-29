using System;
using System.Collections.Generic;
using System.Text;

namespace Waste_Extraction.Models
{
    public class LoginResponse
    {
        public bool IsLoggedIn { get; set; }

        public string JwtToken { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
    }
}
