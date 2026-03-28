using Microsoft.AspNetCore.Mvc;
using PadokaApi.Models;
using System.ComponentModel.DataAnnotations;

[ApiController]
// Define o prefixo de todas as rotas desse controller
// Ex: /api/v1/auth/login
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    // Simula um "banco de dados" em memória
    // ⚠ IMPORTANTE: essa lista é recriada a cada requisição
    // → não persiste dados
    private readonly List<Usuario> usuarios = new List<Usuario>
    {
        new Usuario { Nome = "Lucas", Email = "teste@email.com", Senha = "123" },
        new Usuario { Nome = "Admin", Email = "admin@email.com", Senha = "admin" }
    };

    // Representa o formato do JSON esperado no login
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Senha { get; set; }
    }

    // Endpoint de login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Procura usuário pelo email
        var usuario = usuarios.FirstOrDefault(u => u.Email == request.Email);

        if (usuario == null)
            return Unauthorized("Usuário não encontrado");

        // Valida senha
        if (usuario.Senha != request.Senha)
            return Unauthorized("Senha incorreta");

        // Retorna resposta no formato esperado pelo front
        return Ok(new
        {
            accessToken = "fake-token",
            refreshToken = "fake-refresh",
            expiresIn = 900,
            user = usuario
        });
    }

    // Representa o formato do JSON esperado no cadastro
    public class RegisterRequest
    {
        [Required] public string Nome { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Senha { get; set; }
    }

    // Endpoint de registro
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        // Valida os dados recebidos (DataAnnotations)
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Verifica se já existe usuário com o mesmo email
        var emailExiste = usuarios.Any(u => u.Email == request.Email);

        if (emailExiste)
            return BadRequest("Email já foi cadastrado");

        // Cria novo usuário
        var novoUsuario = new Usuario
        {
            Nome = request.Nome,
            Email = request.Email,
            Senha = request.Senha
        };

        // Adiciona na lista (simulação de persistência)
        usuarios.Add(novoUsuario);

        return Ok("Usuário cadastrado com sucesso");
    }

    // Endpoint que retorna o usuário atual
    // ⚠ Ainda não há autenticação real (JWT), então uso um usuário fake
    [HttpGet("me")]
    public IActionResult Me()
    {
        var usuarioFake = usuarios.First();

        return Ok(usuarioFake);
    }
}

