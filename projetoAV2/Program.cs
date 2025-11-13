using ProjetoAV2.Services;

// Projeto AV2 - Computação Científica
// Autores: Andre Felipe Melo de Oliveira, Paulo Eduardo Lucas, Pedro Pereira Dias

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var menu = new MenuPrincipal();
        menu.Executar();
    }
}
