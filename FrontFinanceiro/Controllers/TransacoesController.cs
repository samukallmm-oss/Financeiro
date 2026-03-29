using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FrontFinanceiro.Models;

namespace FrontFinanceiro.Controllers
{
    public class TransacoesController : Controller
    {
        private readonly HttpClient _httpClient;

        public TransacoesController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://apifinancas.runasp.net/api/");
        }

        public async Task<IActionResult> Index()
        {
            int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuarioLogado == null) return RedirectToAction("Index", "Login");

            var minhasTransacoes = new List<Transacao>();

            try
            {
                var resContas = await _httpClient.GetAsync("Contas");
                if (resContas.IsSuccessStatusCode)
                {
                    var jsonContas = await resContas.Content.ReadAsStringAsync();
                    var contas = JsonSerializer.Deserialize<List<Conta>>(jsonContas, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (contas != null)
                    {
                        var meusIdsDeConta = contas.Where(c => c.IdUsuario == idUsuarioLogado).Select(c => c.IdConta).ToList();

                        var resTransacoes = await _httpClient.GetAsync("Transacoes");
                        if (resTransacoes.IsSuccessStatusCode)
                        {
                            var jsonTransacoes = await resTransacoes.Content.ReadAsStringAsync();
                            var todasTransacoes = JsonSerializer.Deserialize<List<Transacao>>(jsonTransacoes, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                            if (todasTransacoes != null)
                            {
                                minhasTransacoes = todasTransacoes
                                    .Where(t => meusIdsDeConta.Contains(t.IdConta))
                                    .OrderByDescending(t => t.DataTransacao)
                                    .ToList();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                ViewBag.Erro = "Erro ao conectar na API.";
            }

            return View(minhasTransacoes);
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"Transacoes/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Erro"] = "Não foi possível apagar a transação.";
                }
            }
            catch (Exception)
            {
                TempData["Erro"] = "Erro de conexão com a API.";
            }

            return RedirectToAction("Index");
        }
    }
}