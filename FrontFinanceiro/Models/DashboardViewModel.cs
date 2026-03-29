namespace FrontFinanceiro.Models
{
    public class Transacao
    {
        public int IdTransacao { get; set; }
        public int IdConta { get; set; }
        public int IdCategoria { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataTransacao { get; set; }
        public string? Descricao { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class Conta
    {
        public int IdConta { get; set; }
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal SaldoInicial { get; set; }
    }

    public class Categoria
    {
        public int IdCategoria { get; set; }
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public decimal SaldoAtual { get; set; }
        public decimal ReceitasMes { get; set; }
        public decimal DespesasMes { get; set; }
        public List<Transacao> UltimasTransacoes { get; set; } = new List<Transacao>();

        // Novas listas para o formulário!
        public List<Conta> MinhasContas { get; set; } = new List<Conta>();
        public List<Categoria> MinhasCategorias { get; set; } = new List<Categoria>();
    }
}