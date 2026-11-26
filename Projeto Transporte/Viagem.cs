namespace ProjetoTransporte;

public class Viagem
{
    public int Id { get; }
    public Veiculo Veiculo { get; }
    public Garagem Origem { get; }
    public Garagem Destino { get; }
    public int QuantidadePassageiros { get; }
    public DateTime DataHora { get; }

    internal Viagem(int id, Veiculo veiculo, Garagem origem, Garagem destino)
    {
        Id = id;
        Veiculo = veiculo;
        Origem = origem;
        Destino = destino;
        // A liberação representa uma viagem com lotação completa.
        QuantidadePassageiros = veiculo.Capacidade;
        DataHora = DateTime.Now;
    }

    public override string ToString()
    {
        return $"Viagem {Id} | {DataHora:dd/MM/yyyy HH:mm:ss} | " +
               $"Veículo {Veiculo.Id} | {Origem.Nome} -> {Destino.Nome} | " +
               $"{QuantidadePassageiros} passageiros";
    }
}
