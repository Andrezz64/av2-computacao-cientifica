namespace ProjetoAV2.Utils
{
    public static class ValidadorEntrada
    {
        public static bool ValidarSigmaAB(string entrada)
        {
            return entrada.All(c => c == 'a' || c == 'b');
        }

        public static int LerInteiro(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? entrada = Console.ReadLine();
                if (int.TryParse(entrada, out int valor) && valor >= min && valor <= max)
                    return valor;
                Console.WriteLine($"Valor inválido. Entre {min} e {max}.");
            }
        }
    }
}