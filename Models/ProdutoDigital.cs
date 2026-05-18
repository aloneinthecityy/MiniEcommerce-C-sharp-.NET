namespace MiniEcommerce.Models
{
    public class ProdutoDigital : Produto
    {
        public ProdutoDigital(int id, string nome, decimal precoBase)
            : base(id, nome, precoBase) { }

        public override decimal CalcularPrecoFinal()
        {
            return PrecoBase * 0.9m; // 10% de desconto
        }
    }
}