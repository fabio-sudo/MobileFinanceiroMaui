using SQLite;


namespace MauiFinanceApp.Model
{
    [Table("Transacao")]
    public class Transacao
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        public string Descricao { get; set; }

        public decimal Valor { get; set; }

        // true = Entrada, false = Saída
        public bool IsEntrada { get; set; }

        public DateTime Data { get; set; }

        // Propriedade para exibir valor formatado
        [Ignore]
        public string ValorFormatado => $"R$ {Valor:F2}";
        [Ignore]
        public string Tipo => IsEntrada ? "Entrada" : "Saida";

    }


}
