namespace ProjetoLocacao.Models;

public class Contrato
{
    private readonly List<ItemContrato> solicitacoes;
    private readonly Stack<Item> itensLiberados = new();

    public int Numero { get; }
    public Cliente Cliente { get; }
    public DateTime DataSaida { get; }
    public DateTime DataRetorno { get; }
    public bool Liberado { get; private set; }
    public IReadOnlyList<ItemContrato> Solicitacoes => solicitacoes.AsReadOnly();
    // Stack.ToArray retorna os elementos do topo para a base, sem removê-los.
    public IReadOnlyList<Item> ItensPendentes => itensLiberados.ToArray();
    public int QuantidadePendente => itensLiberados.Count;
    public int Diarias => Math.Max(1, (DataRetorno - DataSaida).Days);

    public Contrato(int numero, Cliente cliente, DateTime dataSaida,
        DateTime dataRetorno, IEnumerable<ItemContrato> solicitacoes)
    {
        if (numero <= 0) throw new ArgumentException("Número de contrato inválido.");
        if (dataRetorno.Date < dataSaida.Date)
            throw new ArgumentException("A data de retorno não pode anteceder a saída.");

        Numero = numero;
        Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
        DataSaida = dataSaida.Date;
        DataRetorno = dataRetorno.Date;
        this.solicitacoes = solicitacoes.ToList();
        if (this.solicitacoes.Count == 0)
            throw new ArgumentException("O contrato deve possuir pelo menos uma solicitação.");
    }

    internal void RegistrarLiberacao(IReadOnlyList<Item> ordemSaida)
    {
        if (Liberado) throw new InvalidOperationException("Contrato já liberado.");

        // A pilha é LIFO. Empilhando em ordem inversa, a primeira retirada
        // do estoque fica no topo e é a primeira a ser conferida na devolução.
        for (int i = ordemSaida.Count - 1; i >= 0; i--)
            itensLiberados.Push(ordemSaida[i]);

        Liberado = true;
    }

    public Item ConsultarProximoItem()
    {
        if (!Liberado || itensLiberados.Count == 0)
            throw new InvalidOperationException("Não há itens liberados pendentes de devolução.");
        return itensLiberados.Peek();
    }

    internal Item RetirarProximoItem()
    {
        ConsultarProximoItem();
        return itensLiberados.Pop();
    }

    public decimal CalcularValor()
    {
        decimal total = 0;
        foreach (ItemContrato solicitacao in solicitacoes)
            total += solicitacao.Quantidade * solicitacao.Tipo.ValorDiaria * Diarias;
        return total;
    }
}
