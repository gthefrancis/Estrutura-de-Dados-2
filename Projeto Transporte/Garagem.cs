namespace ProjetoTransporte;

public class Garagem
{
    private readonly Stack<Veiculo> veiculos = new();

    public int Id { get; }
    public string Nome { get; }

    public Garagem(int id, string nome)
    {
        if (id <= 0)
            throw new ArgumentException("O código da garagem deve ser positivo.");
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe o nome da garagem.");

        Id = id;
        Nome = nome.Trim();
    }

    // O último veículo a entrar será o primeiro a sair (LIFO).
    internal void Estacionar(Veiculo veiculo) => veiculos.Push(veiculo);

    internal Veiculo RetirarVeiculo()
    {
        if (EstaVazia())
            throw new InvalidOperationException("Não há veículos nesta garagem.");

        return veiculos.Pop();
    }

    public bool EstaVazia() => veiculos.Count == 0;
    public int QuantidadeVeiculos() => veiculos.Count;

    public long PotencialTransporte()
    {
        return veiculos.Sum(v => (long)v.Capacidade);
    }

    // ToArray preserva a ordem do topo até a base sem retirar veículos.
    public IReadOnlyList<Veiculo> ListarVeiculos() => veiculos.ToArray();

    internal void Limpar() => veiculos.Clear();

    public override string ToString() => $"{Id} - {Nome}";
}
