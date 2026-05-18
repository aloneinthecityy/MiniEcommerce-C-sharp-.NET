using System;
using System.Globalization; 
using MiniEcommerce.Models;
using MiniEcommerce.Services;

Carrinho meuCarrinho = new Carrinho();
bool continuar = true;

Console.WriteLine("=== BEM-VINDO AO SISTEMA DE VENDAS .NET ===");

while (continuar)
{
    Console.WriteLine("\nEscolha uma opção:");
    Console.WriteLine("1 - Adicionar Produto Físico (com frete)");
    Console.WriteLine("2 - Adicionar Produto Digital (com desconto)");
    Console.WriteLine("3 - Ver Carrinho e Finalizar");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.Write("Nome do produto: ");
            string nomeF = Console.ReadLine();
            Console.Write("Preço base: ");
            decimal precoF = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Peso em KG: ");
            double peso = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Produto fisico = new ProdutoFisico(new Random().Next(1, 1000), nomeF, precoF, peso);
            meuCarrinho.Adicionar(fisico, 1);
            Console.WriteLine("Produto adicionado!");
            break;

        case "2":
            Console.Write("Nome do produto digital: ");
            string nomeD = Console.ReadLine();
            Console.Write("Preço base: ");
            decimal precoD = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Produto digital = new ProdutoDigital(new Random().Next(1, 1000), nomeD, precoD);
            meuCarrinho.Adicionar(digital, 1);
            Console.WriteLine("Produto adicionado!");
            break;

        case "3":
            meuCarrinho.MostrarResumo();
            Console.WriteLine("\nObrigado pela compra! Pressione qualquer tecla para encerrar.");
            Console.ReadKey();
            continuar = false;
            break;

        case "0":
            continuar = false;
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}