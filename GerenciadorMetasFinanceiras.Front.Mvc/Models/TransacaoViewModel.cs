namespace GerenciadorMetasFinanceiras.Front.Mvc.Models
{
    public class TransacaoViewModel
    {

        public long Id { get; set; }
        public long MetaFinanceiraId { get; set; }
        public TipoTransacao Tipo { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
    }
}
