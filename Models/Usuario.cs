using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace PadokaApi.Models
{
    public class Usuario
    {
        //propriedades
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime LastAccessAt { get; set; }
        public string Senha { get; set; }
    };    
}
