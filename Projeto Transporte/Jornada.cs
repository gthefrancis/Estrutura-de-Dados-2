namespace ProjetoTransporte;

public class Jornada
{
    private readonly List<Viagem> viagens = new();

    public bool Ativa { get; private set; }
    public DateTime? DataInicio { get; private set; }

    internal void Iniciar()
    {
        if (Ativa)
            throw new InvalidOperationException("A jornada já está ativa.");

        viagens.Clear();
        DataInicio = DateTime.Now;
        Ativa = true;
    }

    internal void RegistrarViagem(Viagem viagem)
    {
        if (!Ativa)
            throw new InvalidOperationException("Inicie a jornada primeiro.");

        viagens.Add(viagem);
    }

    internal int ProximoIdViagem() => viagens.Count + 1;

    public IReadOnlyList<Viagem> ListarViagens(int origem, int destino)
    {
        return viagens.Where(v => v.Origem.Id == origem && v.Destino.Id == destino)
                      .ToArray();
    }

    internal Dictionary<int, long> GerarRelatorio(IEnumerable<Veiculo> veiculos)
    {
        // Inclui também os veículos que não fizeram viagens.
        var relatorio = veiculos.OrderBy(v => v.Id).ToDictionary(v => v.Id, v => 0L);
        foreach (Viagem viagem in viagens)
            relatorio[viagem.Veiculo.Id] += viagem.QuantidadePassageiros;

        return relatorio;
    }

    internal void Encerrar()
    {
        if (!Ativa)
            throw new InvalidOperationException("Não existe jornada ativa.");

        viagens.Clear();
        Ativa = false;
        DataInicio = null;
    }
}
