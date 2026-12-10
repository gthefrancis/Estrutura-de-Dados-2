using ProjetoLocacao.Models;

namespace ProjetoLocacao;

public class Empresa
{
    private readonly Dictionary<int, Cliente> clientes = new();
    private readonly Dictionary<int, TipoEquipamento> tipos = new();
    private readonly Dictionary<int, Item> itens = new();
    private readonly Dictionary<int, Contrato> contratos = new();
    private int proximoContrato = 1;

    public IReadOnlyCollection<Cliente> Clientes => clientes.Values;
    public IReadOnlyCollection<TipoEquipamento> Tipos => tipos.Values;
    public IReadOnlyCollection<Item> Itens => itens.Values;
    public IReadOnlyCollection<Contrato> Contratos => contratos.Values;

    public void CadastrarCliente(int id, string nome)
    {
        if (clientes.ContainsKey(id)) throw new ArgumentException("Já existe um cliente com esse código.");
        clientes.Add(id, new Cliente(id, nome));
    }

    public void CadastrarTipo(int id, string descricao, decimal diaria)
    {
        if (tipos.ContainsKey(id)) throw new ArgumentException("Já existe um tipo com esse código.");
        tipos.Add(id, new TipoEquipamento(id, descricao, diaria));
    }

    public void CadastrarItem(int patrimonio, int idTipo, bool avariado)
    {
        if (itens.ContainsKey(patrimonio)) throw new ArgumentException("Patrimônio já cadastrado.");
        TipoEquipamento tipo = BuscarTipo(idTipo);
        Item item = new(patrimonio, tipo, avariado);
        itens.Add(patrimonio, item);
        if (!item.Avariado) tipo.Enfileirar(item);
    }

    public Cliente BuscarCliente(int id)
    {
        return clientes.TryGetValue(id, out var cliente) ? cliente
            : throw new ArgumentException("Cliente não encontrado.");
    }

    public TipoEquipamento BuscarTipo(int id)
    {
        return tipos.TryGetValue(id, out var tipo) ? tipo
            : throw new ArgumentException("Tipo de equipamento não encontrado.");
    }

    public Contrato BuscarContrato(int numero)
    {
        return contratos.TryGetValue(numero, out var contrato) ? contrato
            : throw new ArgumentException("Contrato não encontrado.");
    }

    public Contrato CadastrarContrato(int idCliente, DateTime saida, DateTime retorno,
        IEnumerable<ItemContrato> solicitacoes)
    {
        Cliente cliente = BuscarCliente(idCliente);
        // Unifica solicitações repetidas do mesmo tipo para não subestimar o estoque.
        List<ItemContrato> consolidadas = new();
        foreach (var grupo in solicitacoes.GroupBy(s => s.Tipo.Id))
        {
            TipoEquipamento tipo = BuscarTipo(grupo.Key);
            int quantidade = grupo.Sum(s => s.Quantidade);
            consolidadas.Add(new ItemContrato(tipo, quantidade));
        }

        Contrato contrato = new(proximoContrato, cliente, saida, retorno, consolidadas);
        contratos.Add(contrato.Numero, contrato);
        proximoContrato++;
        return contrato;
    }

    public IReadOnlyList<Item> LiberarContrato(int numero)
    {
        Contrato contrato = BuscarContrato(numero);
        if (contrato.Liberado) throw new InvalidOperationException("Contrato já liberado.");

        // Valida TODAS as quantidades antes de retirar qualquer item.
        foreach (ItemContrato solicitacao in contrato.Solicitacoes)
        {
            if (solicitacao.Tipo.QuantidadeDisponivel < solicitacao.Quantidade)
                throw new InvalidOperationException($"Estoque insuficiente de {solicitacao.Tipo.Descricao}. " +
                    $"Solicitados: {solicitacao.Quantidade}; disponíveis: {solicitacao.Tipo.QuantidadeDisponivel}.");
        }

        List<Item> ordemSaida = new();
        foreach (ItemContrato solicitacao in contrato.Solicitacoes)
        {
            for (int i = 0; i < solicitacao.Quantidade; i++)
                ordemSaida.Add(solicitacao.Tipo.Retirar());
        }

        contrato.RegistrarLiberacao(ordemSaida);
        return ordemSaida.AsReadOnly();
    }

    // Retorna null se ainda houver equipamentos a devolver; caso contrário, o valor final.
    public decimal? DevolverProximoItem(int numero, bool avariado)
    {
        Contrato contrato = BuscarContrato(numero);
        Item item = contrato.RetirarProximoItem();
        item.RegistrarAvaria(avariado);

        // Só os equipamentos em condições de uso voltam para o final da fila.
        if (!item.Avariado) item.Tipo.Enfileirar(item);

        if (contrato.QuantidadePendente > 0) return null;

        decimal valor = contrato.CalcularValor();
        contratos.Remove(numero);
        return valor;
    }

    public void RegistrarReparo(int patrimonio)
    {
        if (!itens.TryGetValue(patrimonio, out var item))
            throw new ArgumentException("Patrimônio não encontrado.");
        if (!item.Avariado) throw new InvalidOperationException("O item não está avariado.");
        item.RegistrarAvaria(false);
        item.Tipo.Enfileirar(item);
    }
}
