namespace ProjetoTransporte;

public class Veiculo
{
    public int Id { get; }
    public int Capacidade { get; }

    public Veiculo(int id, int capacidade)
    {
        if (id <= 0)
            throw new ArgumentException("O código do veículo deve ser positivo.");
        if (capacidade <= 0)
            throw new ArgumentException("A capacidade deve ser positiva.");

        Id = id;
        Capacidade = capacidade;
    }

    public override string ToString()
    {
        return $"Veículo {Id} - {Capacidade} passageiros";
    }
}
