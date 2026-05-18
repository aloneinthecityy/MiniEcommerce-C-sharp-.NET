using MiniEcommerce.Models;

namespace MiniEcommerce.Services
{
    public class Carrinho
    {
        private List<ItemCarrinho> _itens = new List<ItemCarrinho>();

        public void Adicionar(Produto produto, int quantidade)
        {
            _itens.Add(new ItemCarrinho(produto, quantidade));
        }

        public void MostrarResumo()
        {
            Console.WriteLine("--- RECIBO DO CLIENTE ---");
            foreach (var item in _itens)
            {
                Console.WriteLine($"{item.Quantidade}x {item.Produto.Nome} - Total: {item.Subtotal:C2}");
            }
            Console.WriteLine($"TOTAL GERAL: {CalcularTotal():C2}");
        }

        private decimal CalcularTotal() => _itens.Sum(x => x.Subtotal);
    }
}