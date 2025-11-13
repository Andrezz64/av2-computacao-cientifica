namespace ProjetoAV2.Services
{
    public class ReconhecedorSemiDecisor
    {
        public string Descricao => "L = { a^n b^n | n >= 0 } sobre Σ={a,b}";

        public bool? Reconhecer(string entrada, int limitePassos, out int passosUsados)
        {
            passosUsados = 0;
            
            int i = 0;
            while (i < entrada.Length && entrada[i] == 'a') i++;
            int j = i;
            while (j < entrada.Length && entrada[j] == 'b') j++;
            
            if (j != entrada.Length)
            {
                passosUsados = 1;
                return false;
            }

            int m = i;
            int n = entrada.Length - i;
            
            if (m == n)
            {
                passosUsados = 2;
                return true;
            }

            for (int k = 0; ; k++)
            {
                passosUsados++;
                if (passosUsados > limitePassos) return null;
                if (k == m && k == n) return true;
            }
        }
    }
}