using System.Globalization;
using System.Text;
using ProjetoLocacao.Models;

namespace ProjetoLocacao;

internal static class Program
{
    private static readonly Empresa empresa = new();
    private static readonly CultureInfo cultura = CultureInfo.GetCultureInfo("pt-BR");

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = cultura;

        while (true)
        {
            try
            {
                ExibirMenu();
                switch (LerInteiro("Opção: ", 0))
                {
                    case 0: Console.WriteLine("Sistema encerrado."); return;
                    case 1: CadastrarCliente(); break;
                    case 2: CadastrarTipo(); break;
                    case 3: CadastrarItem(); break;
                    case 4: CadastrarContrato(); break;
                    case 5: LiberarContrato(); break;
                    case 6: DevolverContrato(); break;
                    case 7: ListarDisponiveis(); break;
                    case 8: ListarAvariados(); break;
                    case 9: ListarContratos(); break;
                    case 10: RegistrarReparo(); break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or OverflowException)
            {
                Console.WriteLine($"\nErro: {ex.Message}");
            }
        }
    }

    private static void ExibirMenu()
    {
        Console.WriteLine("\n========== LOCAÇÃO DE EQUIPAMENTOS ==========");
        Console.WriteLine("0  - Finalizar");
        Console.WriteLine("1  - Cadastrar cliente");
        Console.WriteLine("2  - Cadastrar tipo de equipamento");
        Console.WriteLine("3  - Cadastrar item de equipamento");
        Console.WriteLine("4  - Cadastrar contrato");
        Console.WriteLine("5  - Liberar equipamentos do contrato");
        Console.WriteLine("6  - Devolver equipamentos do contrato");
        Console.WriteLine("7  - Listar equipamentos disponíveis");
        Console.WriteLine("8  - Listar equipamentos avariados");
        Console.WriteLine("9  - Listar contratos");
        Console.WriteLine("10 - Registrar reparo de equipamento");
        Console.WriteLine("============================================");
    }

    private static void CadastrarCliente()
    {
        int id = LerInteiro("Código do cliente: ");
        string nome = LerTexto("Nome: ");
        empresa.CadastrarCliente(id, nome);
        Console.WriteLine("Cliente cadastrado com sucesso.");
    }

    private static void CadastrarTipo()
    {
        int id = LerInteiro("Código do tipo: ");
        string descricao = LerTexto("Descrição: ");
        decimal diaria = LerDecimal("Valor da diária (R$): ");
        empresa.CadastrarTipo(id, descricao, diaria);
        Console.WriteLine("Tipo de equipamento cadastrado com sucesso.");
    }

    private static void CadastrarItem()
    {
        if (!ExibirTipos()) return;
        int patrimonio = LerInteiro("Número do patrimônio: ");
        int tipo = LerInteiro("Código do tipo: ");
        bool avariado = LerSimNao("O equipamento está avariado?");
        empresa.CadastrarItem(patrimonio, tipo, avariado);
        Console.WriteLine("Item cadastrado com sucesso.");
    }

    private static void CadastrarContrato()
    {
        if (empresa.Clientes.Count == 0 || empresa.Tipos.Count == 0)
        {
            Console.WriteLine("Cadastre pelo menos um cliente e um tipo de equipamento primeiro.");
            return;
        }

        Console.WriteLine("\nClientes cadastrados:");
        foreach (Cliente cliente in empresa.Clientes.OrderBy(c => c.Id))
            Console.WriteLine($"{cliente.Id} - {cliente.Nome}");

        int idCliente = LerInteiro("Código do cliente: ");
        empresa.BuscarCliente(idCliente);
        DateTime saida = LerData("Data de saída (dd/MM/aaaa): ");
        DateTime retorno = LerData("Data de retorno (dd/MM/aaaa): ");
        if (retorno < saida)
            throw new ArgumentException("A data de retorno não pode anteceder a saída.");

        List<ItemContrato> solicitacoes = new();
        ExibirTipos();
        Console.WriteLine("Informe os tipos desejados. Digite 0 para concluir.");
        while (true)
        {
            int idTipo = LerInteiro("Código do tipo (0 para concluir): ", 0);
            if (idTipo == 0) break;
            TipoEquipamento tipo;
            try { tipo = empresa.BuscarTipo(idTipo); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); continue; }

            int quantidade = LerInteiro("Quantidade: ");
            solicitacoes.Add(new ItemContrato(tipo, quantidade));
        }

        if (solicitacoes.Count == 0)
        {
            Console.WriteLine("Cadastro cancelado: nenhum equipamento solicitado.");
            return;
        }

        Contrato contrato = empresa.CadastrarContrato(idCliente, saida, retorno, solicitacoes);
        Console.WriteLine($"Contrato nº {contrato.Numero} cadastrado com sucesso.");
        Console.WriteLine($"Diárias previstas: {contrato.Diarias}");
        Console.WriteLine($"Valor previsto: {contrato.CalcularValor():C2}");
    }

    private static void LiberarContrato()
    {
        if (empresa.Contratos.Count == 0) { Console.WriteLine("Não há contratos cadastrados."); return; }
        ListarContratos();
        int numero = LerInteiro("Número do contrato: ");
        IReadOnlyList<Item> liberados = empresa.LiberarContrato(numero);
        Console.WriteLine("\nEquipamentos liberados, em ordem de saída:");
        foreach (Item item in liberados)
            Console.WriteLine($"Patrimônio {item.Patrimonio} - {item.Tipo.Descricao}");
    }

    private static void DevolverContrato()
    {
        if (empresa.Contratos.Count == 0) { Console.WriteLine("Não há contratos cadastrados."); return; }
        ListarContratos();
        int numero = LerInteiro("Número do contrato: ");
        Contrato contrato = empresa.BuscarContrato(numero);
        if (!contrato.Liberado)
            throw new InvalidOperationException("O contrato ainda não foi liberado.");

        while (contrato.QuantidadePendente > 0)
        {
            Item item = contrato.ConsultarProximoItem();
            Console.WriteLine($"\nPatrimônio {item.Patrimonio} - {item.Tipo.Descricao}");
            Console.WriteLine($"Itens pendentes: {contrato.QuantidadePendente}");
            string resposta = LerTexto("Apresenta avaria? (S/N, V para voltar ao menu): ").ToUpperInvariant();
            if (resposta == "V") return;
            if (resposta != "S" && resposta != "N")
            {
                Console.WriteLine("Informe S, N ou V.");
                continue;
            }

            decimal? valor = empresa.DevolverProximoItem(numero, resposta == "S");
            Console.WriteLine(resposta == "S" ? "Item registrado como avariado." : "Item devolvido ao final da fila.");
            if (valor.HasValue)
            {
                Console.WriteLine($"\nValor devido: {valor.Value:C2}");
                Console.WriteLine("Todos os itens foram devolvidos. Contrato encerrado e removido.");
                return;
            }
        }
    }

    private static bool ExibirTipos()
    {
        if (empresa.Tipos.Count == 0)
        {
            Console.WriteLine("Nenhum tipo de equipamento cadastrado.");
            return false;
        }
        Console.WriteLine("\nTipos de equipamentos:");
        foreach (TipoEquipamento tipo in empresa.Tipos.OrderBy(t => t.Id))
            Console.WriteLine($"{tipo.Id} - {tipo.Descricao} | Diária: {tipo.ValorDiaria:C2} | Disponíveis: {tipo.QuantidadeDisponivel}");
        return true;
    }

    private static void ListarDisponiveis()
    {
        if (!ExibirTipos()) return;
        Console.WriteLine("\nFilas de disponibilidade (primeiro a sair → último a sair):");
        foreach (TipoEquipamento tipo in empresa.Tipos.OrderBy(t => t.Id))
        {
            string fila = string.Join(" -> ", tipo.ItensDisponiveis.Select(i => i.Patrimonio));
            Console.WriteLine($"{tipo.Descricao}: {(fila.Length == 0 ? "Fila vazia" : fila)}");
        }
    }

    private static void ListarAvariados()
    {
        var avariados = empresa.Itens.Where(i => i.Avariado).OrderBy(i => i.Patrimonio).ToList();
        if (avariados.Count == 0) { Console.WriteLine("Não há equipamentos avariados."); return; }
        Console.WriteLine("\nEquipamentos avariados:");
        foreach (Item item in avariados)
            Console.WriteLine($"Patrimônio {item.Patrimonio} - {item.Tipo.Descricao}");
    }

    private static void ListarContratos()
    {
        if (empresa.Contratos.Count == 0) { Console.WriteLine("Não há contratos cadastrados."); return; }
        foreach (Contrato contrato in empresa.Contratos.OrderBy(c => c.Numero))
        {
            Console.WriteLine($"\nContrato nº {contrato.Numero} | Cliente: {contrato.Cliente.Nome}");
            Console.WriteLine($"Saída: {contrato.DataSaida:dd/MM/yyyy} | Retorno: {contrato.DataRetorno:dd/MM/yyyy}");
            Console.WriteLine($"Situação: {(contrato.Liberado ? "Liberado" : "Agendado")}");
            foreach (ItemContrato solicitacao in contrato.Solicitacoes)
                Console.WriteLine($"  {solicitacao.Tipo.Descricao}: {solicitacao.Quantidade} unidade(s)");
            if (contrato.Liberado)
                Console.WriteLine($"  Patrimônios pendentes: {string.Join(", ", contrato.ItensPendentes.Select(i => i.Patrimonio))}");
            Console.WriteLine($"Valor previsto: {contrato.CalcularValor():C2}");
        }
    }

    private static void RegistrarReparo()
    {
        if (!empresa.Itens.Any(i => i.Avariado)) { Console.WriteLine("Não há equipamentos avariados."); return; }
        ListarAvariados();
        empresa.RegistrarReparo(LerInteiro("Patrimônio reparado: "));
        Console.WriteLine("Equipamento reparado e colocado no final da fila de disponibilidade.");
    }

    private static string LerLinha(string mensagem)
    {
        Console.Write(mensagem);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    private static string LerTexto(string mensagem)
    {
        while (true)
        {
            string texto = LerLinha(mensagem).Trim();
            if (texto.Length > 0) return texto;
            Console.WriteLine("O campo não pode ficar vazio.");
        }
    }

    private static int LerInteiro(string mensagem, int minimo = 1)
    {
        while (true)
        {
            if (int.TryParse(LerLinha(mensagem), out int numero) && numero >= minimo) return numero;
            Console.WriteLine($"Informe um número inteiro maior ou igual a {minimo}.");
        }
    }

    private static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            if (decimal.TryParse(LerLinha(mensagem), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                cultura, out decimal valor) && valor > 0) return valor;
            Console.WriteLine("Informe um valor positivo (ex.: 50,00).");
        }
    }

    private static DateTime LerData(string mensagem)
    {
        while (true)
        {
            if (DateTime.TryParseExact(LerLinha(mensagem), "dd/MM/yyyy", cultura, DateTimeStyles.None, out DateTime data)) return data;
            Console.WriteLine("Data inválida. Utilize dd/MM/aaaa.");
        }
    }

    private static bool LerSimNao(string mensagem)
    {
        while (true)
        {
            string resposta = LerLinha(mensagem + " (S/N): ").Trim().ToUpperInvariant();
            if (resposta == "S") return true;
            if (resposta == "N") return false;
            Console.WriteLine("Informe S ou N.");
        }
    }
}
