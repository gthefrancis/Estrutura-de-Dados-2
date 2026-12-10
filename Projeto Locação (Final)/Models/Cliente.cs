namespace ProjetoLocacao.Models;

public class Cliente
{
    public int Id { get; }
    public string Nome { get; }

    public Cliente(int id, string nome)
    {
        if (id <= 0) throw new ArgumentException("O código deve ser positivo.");
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Informe o nome.");
        Id = id;
        Nome = nome.Trim();
    }
}
