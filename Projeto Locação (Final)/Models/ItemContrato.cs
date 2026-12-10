namespace ProjetoLocacao.Models;

public class ItemContrato
{
    public TipoEquipamento Tipo { get; }
    public int Quantidade { get; }

    public ItemContrato(TipoEquipamento tipo, int quantidade)
    {
        if (quantidade <= 0) throw new ArgumentException("A quantidade deve ser positiva.");
        Tipo = tipo ?? throw new ArgumentNullException(nameof(tipo));
        Quantidade = quantidade;
    }
}
