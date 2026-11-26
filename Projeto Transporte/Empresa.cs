namespace ProjetoTransporte;

public class Empresa
{
    private readonly List<Veiculo> veiculos = new();
    private readonly List<Garagem> garagens = new();
    private readonly Jornada jornada = new();

    public bool JornadaAtiva => jornada.Ativa;
    public IReadOnlyList<Garagem> Garagens => garagens.AsReadOnly();

    public void CadastrarVeiculo(Veiculo veiculo)
    {
        ExigirJornadaEncerrada();
        if (veiculos.Any(v => v.Id == veiculo.Id))
            throw new InvalidOperationException("Já existe um veículo com esse código.");

        veiculos.Add(veiculo);
    }

    public void CadastrarGaragem(Garagem garagem)
    {
        ExigirJornadaEncerrada();
        if (garagens.Any(g => g.Id == garagem.Id))
            throw new InvalidOperationException("Já existe uma garagem com esse código.");

        garagens.Add(garagem);
    }

    public Garagem BuscarGaragem(int id)
    {
        return garagens.Find(g => g.Id == id)
               ?? throw new InvalidOperationException($"Garagem {id} não encontrada.");
    }

    public void IniciarJornada()
    {
        ExigirJornadaEncerrada();
        if (garagens.Count < 2)
            throw new InvalidOperationException("Cadastre pelo menos duas garagens.");
        if (veiculos.Count == 0)
            throw new InvalidOperationException("Cadastre pelo menos um veículo.");

        DistribuirVeiculos();
        jornada.Iniciar();
    }

    private void DistribuirVeiculos()
    {
        foreach (Garagem garagem in garagens)
            garagem.Limpar();

        // Distribuição circular: funciona com duas ou mais garagens.
        var frota = veiculos.OrderBy(v => v.Id).ToList();
        var destinos = garagens.OrderBy(g => g.Id).ToList();
        for (int i = 0; i < frota.Count; i++)
            destinos[i % destinos.Count].Estacionar(frota[i]);
    }

    public Viagem RealizarViagem(int idOrigem, int idDestino)
    {
        if (!jornada.Ativa)
            throw new InvalidOperationException("Inicie a jornada antes de liberar viagens.");

        var (origem, destino) = ValidarRota(idOrigem, idDestino);
        if (origem.EstaVazia())
            throw new InvalidOperationException("Garagem de origem vazia. Aguarde o retorno de um veículo.");

        Veiculo veiculo = origem.RetirarVeiculo(); // Pop
        Viagem viagem = new(jornada.ProximoIdViagem(), veiculo, origem, destino);
        destino.Estacionar(veiculo); // Push: chegada imediata na simulação
        jornada.RegistrarViagem(viagem);
        return viagem;
    }

    public Dictionary<int, long> EncerrarJornada()
    {
        if (!jornada.Ativa)
            throw new InvalidOperationException("Não existe jornada ativa.");

        // Gera uma cópia dos totais antes de limpar as ocorrências.
        var relatorio = jornada.GerarRelatorio(veiculos);
        jornada.Encerrar();
        return relatorio;
    }

    public IReadOnlyList<Viagem> ListarViagens(int origem, int destino)
    {
        ValidarRota(origem, destino);
        return jornada.ListarViagens(origem, destino);
    }

    public int QuantidadeViagens(int origem, int destino)
    {
        return ListarViagens(origem, destino).Count;
    }

    public long QuantidadePassageiros(int origem, int destino)
    {
        return ListarViagens(origem, destino).Sum(v => (long)v.QuantidadePassageiros);
    }

    private (Garagem Origem, Garagem Destino) ValidarRota(int idOrigem, int idDestino)
    {
        if (idOrigem == idDestino)
            throw new InvalidOperationException("Origem e destino devem ser diferentes.");

        return (BuscarGaragem(idOrigem), BuscarGaragem(idDestino));
    }

    private void ExigirJornadaEncerrada()
    {
        if (jornada.Ativa)
            throw new InvalidOperationException("Encerre a jornada antes de realizar esta operação.");
    }
}
