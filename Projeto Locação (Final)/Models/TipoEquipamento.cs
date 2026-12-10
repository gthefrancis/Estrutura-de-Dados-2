namespace ProjetoLocacao.Models;

public class TipoEquipamento
{
    private readonly Queue<Item> disponiveis = new();

    public int Id { get; }
    public string Descricao { get; }
    public decimal ValorDiaria { get; }
    public int QuantidadeDisponivel => disponiveis.Count;
    public IReadOnlyList<Item> ItensDisponiveis => disponiveis.ToArray();

    public TipoEquipamento(int id, string descricao, decimal valorDiaria)
    {
        if (id <= 0) throw new ArgumentException("O código deve ser positivo.");
        if (string.IsNullOrWhiteSpace(descricao)) throw new ArgumentException("Informe a descrição.");
        if (valorDiaria <= 0) throw new ArgumentException("A diária deve ser positiva.");
        Id = id;
        Descricao = descricao.Trim();
        ValorDiaria = valorDiaria;
    }

    internal void Enfileirar(Item item)
    {
        if (item.Tipo != this || item.Avariado || disponiveis.Contains(item))
            throw new InvalidOperationException("Item inválido para a fila de disponibilidade.");

        disponiveis.Enqueue(item);
    }

    internal Item Retirar()
    {
        if (disponiveis.Count == 0)
            throw new InvalidOperationException("Não há itens disponíveis desse tipo.");

        return disponiveis.Dequeue();
    }
}
