using System.Dynamic;

namespace SistemaLoja.Models;

public class Produto
{
    public Produto(string nome, string categoria)
    {
        Nome = nome;
        
    }
    public string Nome { get; set; }
    public decimal Preco { get; }
    public string Categoria { get; set; }
    public string Cor { get; }
    public double Tamanho { get; }
    public int QtdEstoque { get; } 
}
