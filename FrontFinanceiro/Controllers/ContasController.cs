using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FrontFinanceiro.Models;

namespace FrontFinanceiro.Controllers
{
    public class ContasController : Controller
    {
        private readonly HttpClient _httpClient;

        public ContasController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://apifinancas.runasp.net/api/");
        }

        public async Task<IActionResult> Index()
        {
            int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuarioLogado == null) return RedirectToAction("Index", "Login");

            var minhasContas = new List<Conta>();

            try
            {
                var response = await _httpClient.GetAsync("Contas");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var todasContas = JsonSerializer.Deserialize<List<Conta>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (todasContas != null)
                    {
                        minhasContas = todasContas.Where(c => c.IdUsuario == idUsuarioLogado).ToList();
                    }
                }
            }
            catch (Exception)
            {
                ViewBag.Erro = "Erro ao conectar na API.";
            }

            return View(minhasContas);
        }

        [HttpPost]
        public async Task<IActionResult> NovaConta(Conta conta)
        {
            int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuarioLogado == null) return RedirectToAction("Index", "Login");

            conta.IdUsuario = idUsuarioLogado.Value;

            try
            {
                var response = await _httpClient.PostAsJsonAsync("Contas", conta);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Erro"] = "Não foi possível criar a conta.";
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