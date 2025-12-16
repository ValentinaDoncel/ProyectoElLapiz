using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ElLapiz.JWT
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _config;
        public JwtTokenGenerator(IConfiguration config)
        {
            _config = config;
        }
        public string GeneradorToken(string email, int idRol) //string rol="Admi")
        {
            var key = Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]);
            var Claims = new[]
            {
                //aquí hay que agregar la autenticación por roles
                new Claim(ClaimTypes.Name, email),
                new Claim("rol", idRol.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: Claims,
                expires: DateTime.UtcNow
                .AddMinutes(double.Parse(_config["JwtSettings:ExpiresInMinutes"])),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
