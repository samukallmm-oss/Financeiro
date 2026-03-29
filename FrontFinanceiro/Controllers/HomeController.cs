using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using FrontFinanceiro.Models;

namespace FrontFinanceiro.Controllers;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;

    public HomeController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("http://apifinancas.runasp.net/api/");
    }

    public async Task<IActionResult> Index()
    {
        int? idUsuarioLogado = HttpContext.Session.GetInt32("IdUsuario");
        if (idUsuarioLogado == null)
        {
            return RedirectToAction("Index", "Login");
        }

        ViewBag.NomeUsuario = HttpContext.Session.GetString("NomeUsuario");

        var dashboard = new DashboardViewModel();

        try
        {
            var resContas = await _httpClient.GetAsync("Contas");
            if (resContas.IsSuccessStatusCode)
            {
                var jsonContas = await resContas.Content.ReadAsStringAsync();
                var todasContas = System.Text.Json.JsonSerializer.Deserialize<List<Conta>>(jsonContas, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (todasContas != null) dashboard.MinhasContas = todasContas.Where(c => c.IdUsuario == idUsuarioLogado).ToList();
            }

            var resCategorias = await _httpClient.GetAsync("Categorias");
            if (resCategorias.IsSuccessStatusCode)
            {
                var jsonCategorias = await resCategorias.Content.ReadAsStringAsync();
                var todasCategorias = System.Text.Json.JsonSerializer.Deserialize<List<Categoria>>(jsonCategorias, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (todasCategorias != null) dashboard.MinhasCategorias = todasCategorias.Where(c => c.IdUsuario == idUsuarioLogado).ToList();
            }

            var response = await _httpClient.GetAsync("Transacoes");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var todasTransacoes = System.Text.Json.JsonSerializer.Deserialize<List<Transacao>>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (todasTransacoes != null)
                {
                    var meusIdsDeConta = dashboard.MinhasContas.Select(c => c.IdConta).ToList();
                    var minhasTransacoes = todasTransacoes.Where(t => meusIdsDeConta.Contains(t.IdConta)).ToList();

                    var mesAtual = DateTime.Now.Month;
                    var anoAtual = DateTime.Now.Year;

                    dashboard.ReceitasMes = minhasTransacoes.Where(t => t.Valor > 0 && t.DataTransacao.Month == mesAtual && t.DataTransacao.Year == anoAtual).Sum(t => t.Valor);
                    dashboard.DespesasMes = minhasTransacoes.Where(t => t.Valor < 0 && t.DataTransacao.Month == mesAtual && t.DataTransacao.Year == anoAtual).Sum(t => t.Valor);

                    dashboard.SaldoAtual = minhasTransacoes.Sum(t => t.Valor);

                    dashboard.UltimasTransacoes = minhasTransacoes.OrderByDescending(t => t.DataTransacao).Take(5).ToList();
                }
            }
        }
        catch (Exception)
        {
            ViewBag.ErroApi = "Não foi possível conectar à API.";
        }

        return View(dashboard);
    }
    [HttpPost]
    public async Task<IActionResult> NovaTransacao(Transacao transacao)
    {
        try
        {
            // Faz o disparo (POST) dos dados do formulário lá pra sua API
            var response = await _httpClient.PostAsJsonAsync("Transacoes", transacao);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Erro"] = "Erro ao salvar: Verifique se os IDs da Conta e Categoria existem no banco.";
                return RedirectToAction("Index");
            }
        }
        catch (Exception)
        {
            TempData["Erro"] = "A API não está respondendo. Ela está ligada?";
            return RedirectToAction("Index");
        }
    }
}
