namespace ProjetoLocacao.Models;

public class Item
{
    public int Patrimonio { get; }
    public TipoEquipamento Tipo { get; }
    public bool Avariado { get; private set; }

    public Item(int patrimonio, TipoEquipamento tipo, bool avariado)
    {
        if (patrimonio <= 0) throw new ArgumentException("O patrimônio deve ser positivo.");
        Patrimonio = patrimonio;
        Tipo = tipo ?? throw new ArgumentNullException(nameof(tipo));
        Avariado = avariado;
    }

    internal void RegistrarAvaria(bool avariado)
    {
        Avariado = avariado;
    }
}
