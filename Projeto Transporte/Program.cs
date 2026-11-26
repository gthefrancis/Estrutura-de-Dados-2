using System.Text;

namespace ProjetoTransporte;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Empresa empresa = new();
        CadastrarDadosIniciais(empresa);

        try
        {
            int opcao;
            do
            {
                ExibirMenu(empresa.JornadaAtiva);
                opcao = LerInteiro("Escolha uma opção: ", 0, 9);
                Console.WriteLine();

                try
                {
                    switch (opcao)
                    {
                        case 0:
                            if (empresa.JornadaAtiva)
                                Console.WriteLine("Aviso: a jornada ativa será descartada ao sair.");
                            Console.WriteLine("Programa finalizado.");
                            break;
                        case 1:
                            CadastrarVeiculo(empresa);
                            break;
                        case 2:
                            CadastrarGaragem(empresa);
                            break;
                        case 3:
                            empresa.IniciarJornada();
                            Console.WriteLine("Jornada iniciada. Veículos distribuídos!");
                            ExibirGaragens(empresa);
                            break;
                        case 4:
                            EncerrarJornada(empresa);
                            break;
                        case 5:
                            LiberarViagem(empresa);
                            break;
                        case 6:
                            ListarVeiculos(empresa);
                            break;
                        case 7:
                        case 8:
                        case 9:
                            ConsultarViagens(empresa, opcao);
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Operação não realizada: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Dados inválidos: {ex.Message}");
                }
            } while (opcao != 0);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nEntrada encerrada. Programa finalizado.");
        }
    }

    private static void CadastrarDadosIniciais(Empresa empresa)
    {
        empresa.CadastrarGaragem(new Garagem(1, "Congonhas"));
        empresa.CadastrarGaragem(new Garagem(2, "Guarulhos"));

        const int capacidadeInicial = 10;
        for (int i = 1; i <= 8; i++)
            empresa.CadastrarVeiculo(new Veiculo(i, capacidadeInicial));
    }

    private static void ExibirMenu(bool jornadaAtiva)
    {
        Console.WriteLine("\n========== PROJETO TRANSPORTE ==========");
        Console.WriteLine($"Jornada: {(jornadaAtiva ? "ATIVA" : "ENCERRADA")}");
        Console.WriteLine("0. Finalizar");
        Console.WriteLine("1. Cadastrar veículo");
        Console.WriteLine("2. Cadastrar garagem");
        Console.WriteLine("3. Iniciar jornada");
        Console.WriteLine("4. Encerrar jornada");
        Console.WriteLine("5. Liberar viagem de uma determinada origem para um determinado destino");
        Console.WriteLine("6. Listar veículos em determinada garagem (quantidade e potencial de transporte)");
        Console.WriteLine("7. Informar quantidade de viagens efetuadas de uma determinada origem para um determinado destino");
        Console.WriteLine("8. Listar viagens efetuadas de uma determinada origem para um determinado destino");
        Console.WriteLine("9. Informar quantidade de passageiros transportados de uma determinada origem para um determinado destino");
        Console.WriteLine("========================================");
    }

    private static void CadastrarVeiculo(Empresa empresa)
    {
        if (empresa.JornadaAtiva)
            throw new InvalidOperationException("Encerre a jornada antes de cadastrar veículos.");

        int id = LerInteiro("Código do veículo: ", 1);
        int capacidade = LerInteiro("Capacidade de passageiros: ", 1);
        empresa.CadastrarVeiculo(new Veiculo(id, capacidade));
        Console.WriteLine("Veículo cadastrado com sucesso!");
    }

    private static void CadastrarGaragem(Empresa empresa)
    {
        if (empresa.JornadaAtiva)
            throw new InvalidOperationException("Encerre a jornada antes de cadastrar garagens.");

        int id = LerInteiro("Código da garagem: ", 1);
        Console.Write("Nome da garagem: ");
        string nome = Console.ReadLine() ?? throw new EndOfStreamException();
        empresa.CadastrarGaragem(new Garagem(id, nome));
        Console.WriteLine("Garagem cadastrada com sucesso!");
    }

    private static void ExibirGaragens(Empresa empresa)
    {
        Console.WriteLine("\nGaragens disponíveis:");
        foreach (Garagem garagem in empresa.Garagens.OrderBy(g => g.Id))
            Console.WriteLine($"{garagem} ({garagem.QuantidadeVeiculos()} veículo(s))");
    }

    private static (int Origem, int Destino) LerRota(Empresa empresa)
    {
        ExibirGaragens(empresa);
        int origem = LerInteiro("Código da origem: ", 1);
        int destino = LerInteiro("Código do destino: ", 1);
        return (origem, destino);
    }

    private static void LiberarViagem(Empresa empresa)
    {
        if (!empresa.JornadaAtiva)
            throw new InvalidOperationException("Inicie a jornada antes de liberar viagens.");

        var (origem, destino) = LerRota(empresa);
        Viagem viagem = empresa.RealizarViagem(origem, destino);
        Console.WriteLine("Viagem realizada com lotação completa!");
        Console.WriteLine(viagem);
    }

    private static void ListarVeiculos(Empresa empresa)
    {
        ExibirGaragens(empresa);
        int id = LerInteiro("Código da garagem: ", 1);
        Garagem garagem = empresa.BuscarGaragem(id);

        Console.WriteLine($"\nGaragem: {garagem.Nome}");
        Console.WriteLine($"Quantidade de veículos: {garagem.QuantidadeVeiculos()}");
        Console.WriteLine($"Potencial de transporte: {garagem.PotencialTransporte()} passageiros");

        if (garagem.EstaVazia())
        {
            Console.WriteLine("Garagem vazia.");
            return;
        }

        Console.WriteLine("Veículos (do topo para a base da pilha):");
        bool primeiro = true;
        foreach (Veiculo veiculo in garagem.ListarVeiculos())
        {
            Console.WriteLine($"{veiculo}{(primeiro ? " (próximo a sair)" : "")}");
            primeiro = false;
        }
    }

    private static void ConsultarViagens(Empresa empresa, int opcao)
    {
        var (origem, destino) = LerRota(empresa);
        // A consulta é direcional: ida e volta são contabilizadas separadamente.
        switch (opcao)
        {
            case 7:
                Console.WriteLine($"Quantidade de viagens: {empresa.QuantidadeViagens(origem, destino)}");
                break;
            case 8:
                var viagens = empresa.ListarViagens(origem, destino);
                if (viagens.Count == 0)
                    Console.WriteLine("Nenhuma viagem registrada para essa rota.");
                else
                    foreach (Viagem viagem in viagens)
                        Console.WriteLine(viagem);
                break;
            case 9:
                Console.WriteLine($"Passageiros transportados: {empresa.QuantidadePassageiros(origem, destino)}");
                break;
        }
    }

    private static void EncerrarJornada(Empresa empresa)
    {
        var relatorio = empresa.EncerrarJornada();
        Console.WriteLine("\n========== RELATÓRIO DA JORNADA ==========");
        Console.WriteLine($"{"Veículo",-15}{"Passageiros",15}");
        foreach (var item in relatorio.OrderBy(r => r.Key))
            Console.WriteLine($"{item.Key,-15}{item.Value,15}");
        Console.WriteLine($"{"Total",-15}{relatorio.Values.Sum(),15}");
        Console.WriteLine("Jornada encerrada. Histórico de viagens limpo.");
    }

    private static int LerInteiro(string mensagem, int minimo, int maximo = int.MaxValue)
    {
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(entrada, out int valor) && valor >= minimo && valor <= maximo)
                return valor;

            Console.WriteLine($"Informe um número inteiro entre {minimo} e {maximo}.");
        }
    }
}
