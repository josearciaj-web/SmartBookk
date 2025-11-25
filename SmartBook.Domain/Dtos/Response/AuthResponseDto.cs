using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Response
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public DateTime Expiracion { get; set; }
        public UsuarioResponseDto Usuario { get; set; }
    }
}
