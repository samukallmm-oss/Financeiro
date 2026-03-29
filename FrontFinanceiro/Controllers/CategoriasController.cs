using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FrontFinanceiro.Models;

namespace FrontFinanceiro.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly HttpClient _httpClient;

        public CategoriasController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://apifinancas.runasp.net/api/");
        }

        public async Task<IActionResult> Index()
        {
            int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuarioLogado == null) return RedirectToAction("Index", "Login");

            var minhasCategorias = new List<Categoria>();

            try
            {
                var response = await _httpClient.GetAsync("Categorias");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var todasCategorias = JsonSerializer.Deserialize<List<Categoria>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (todasCategorias != null)
                    {
                        minhasCategorias = todasCategorias.Where(c => c.IdUsuario == idUsuarioLogado).ToList();
                    }
                }
            }
            catch (Exception)
            {
                ViewBag.Erro = "Erro ao conectar na API.";
            }

            return View(minhasCategorias);
        }

        [HttpPost]
        public async Task<IActionResult> NovaCategoria(Categoria categoria)
        {
            int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuarioLogado == null) return RedirectToAction("Index", "Login");

            categoria.IdUsuario = idUsuarioLogado.Value;

            try
            {
                var response = await _httpClient.PostAsJsonAsync("Categorias", categoria);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Erro"] = "Não foi possível criar a categoria.";
                }
            }
            catch (Exception)
            {
                TempData["Erro"] = "A API não está respondendo.";
            }

            return RedirectToAction("Index");
        }
    }
}