using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{
    /// <summary>
    /// AppTokens
    /// </summary>
    public class AppTokens
    {

        /// <summary>
        /// GenerateRefreshToken
        /// </summary>
        /// <returns></returns>
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }



        /// <summary>
        /// GenerateAccessToken
        /// </summary>
        /// <param name="username"></param>
        /// <param name="roles"></param>
        /// <param name="secret"></param>
        /// <param name="aud"></param>
        /// <param name="iss"></param>
        /// <returns></returns>
        public string GenerateAccessToken(string username, string roles, string secret, string aud, string iss)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("name", username)
                }),
                Expires = DateTime.UtcNow.AddMinutes(240),
                Issuer = iss,
                Audience = aud,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
            };

            // Agregar los roles como claims separados
            string[] rolesArray = roles.Split(',');
            foreach (var role in rolesArray)
            {
                tokenDescriptor.Subject.AddClaim(new Claim("roles", role));
            }


            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
