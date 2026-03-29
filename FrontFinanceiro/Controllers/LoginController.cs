using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FrontFinanceiro.Models; // Usando os models que já temos

namespace FrontFinanceiro.Controllers
{
    public class LoginController : Controller
    {
        private readonly HttpClient _httpClient;

        public LoginController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://apifinancas.runasp.net/api/");
        }

        // Exibe a tela de login
        public IActionResult Index()
        {
            // Se já estiver logado, joga pro Dashboard
            if (HttpContext.Session.GetInt32("IdUsuario") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // Recebe os dados do formulário
        [HttpPost]
        public async Task<IActionResult> Entrar(string email, string senha)
        {
            try
            {
                var response = await _httpClient.GetAsync("Usuarios");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var usuarios = JsonSerializer.Deserialize<List<UsuarioTemporario>>(
                        json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    var usuarioLogado = usuarios?.FirstOrDefault(u =>
                        u.Email == email &&
                        BCrypt.Net.BCrypt.Verify(senha, u.SenhaHash)
                    );

                    if (usuarioLogado != null)
                    {
                        // SUCESSO! Guarda o ID e o Nome na Sessão
                        HttpContext.Session.SetInt32("IdUsuario", usuarioLogado.IdUsuario);
                        HttpContext.Session.SetString("NomeUsuario", usuarioLogado.Nome);

                        // Manda pro Dashboard
                        return RedirectToAction("Index", "Home");
                    }
                }

                ViewBag.Erro = "E-mail ou senha incorretos!";
                return View("Index");
            }
            catch (Exception)
            {
                ViewBag.Erro = "Erro ao conectar na API. Ela está rodando?";
                return View("Index");
            }
        }
        // Exibe a tela de Cadastro
        public IActionResult Cadastro()
        {
            return View();
        }

        // Recebe os dados do formulário de Cadastro e manda pra API
        [HttpPost]
        public async Task<IActionResult> Registrar(string nome, string email, string senha)
        {
            try
            {
                string senhaCriptografada = BCrypt.Net.BCrypt.HashPassword(senha);

                var novoUsuario = new
                {
                    nome = nome,
                    email = email,
                    senhaHash = senhaCriptografada // Manda o Hash pro banco, e não a senha real!
                };
                var response = await _httpClient.PostAsJsonAsync("Usuarios", novoUsuario);

                if (response.IsSuccessStatusCode)
                {
                    // Se a API aceitou, o cadastro deu certo!
                    // Vamos ler os dados que a API devolveu (ela devolve o usuário com o ID gerado)
                    var json = await response.Content.ReadAsStringAsync();
                    var usuarioCriado = JsonSerializer.Deserialize<UsuarioTemporario>(
                        json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    if (usuarioCriado != null)
                    {
                        HttpContext.Session.SetInt32("IdUsuario", usuarioCriado.IdUsuario);
                        HttpContext.Session.SetString("NomeUsuario", usuarioCriado.Nome);

                        return RedirectToAction("Index", "Home");
                    }
                }

                // Se caiu aqui, a API recusou (provavelmente o e-mail já existe no banco)
                ViewBag.Erro = "Não foi possível criar a conta. Esse e-mail já está em uso?";
                return View();
            }
            catch (Exception)
            {
                ViewBag.Erro = "Erro ao conectar na API. Ela está rodando?";
                return View();
            }
        }
        // Para sair do sistema
        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // Classe rápida só pra ler o JSON do usuário que vem da API
        public class UsuarioTemporario
        {
            public int IdUsuario { get; set; }
            public string Nome { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string SenhaHash { get; set; } = string.Empty;
        }
    }
}