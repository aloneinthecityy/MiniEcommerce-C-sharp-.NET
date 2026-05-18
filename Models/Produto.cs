namespace MiniEcommerce.Models
{
    public abstract class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public Produto(int id, string nome, decimal precoBase)
        {
            Id = id;
            Nome = nome;
            PrecoBase = precoBase;
        }

        public abstract decimal CalcularPrecoFinal();
    }
}