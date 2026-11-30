
//ola
>>>>>>> e0c914b2fd27bc50ffe00254f635fc77715165ef
namespace ShopeeMVC.Models
{
    public class CarrinhoItem
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public decimal Subtotal
        {
            get
            {
                return Preco * Quantidade;
            }
        }
    }
}
