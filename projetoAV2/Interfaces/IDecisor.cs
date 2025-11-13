namespace ProjetoAV2.Interfaces
{
    public interface IDecisor
    {
        bool Decidir(string entrada);
        string Descricao { get; }
    }
}