namespace MiniEcommerce.Models
{
    public class ProdutoFisico : Produto
    {
        public double Peso { get; set; }

        public ProdutoFisico(int id, string nome, decimal precoBase, double peso)
            : base(id, nome, precoBase)
        {
            Peso = peso;
        }

        public override decimal CalcularPrecoFinal()
        {
            return PrecoBase + (decimal)(Peso * 2.0); // R$ 2,00 por kg
        }
    }
}