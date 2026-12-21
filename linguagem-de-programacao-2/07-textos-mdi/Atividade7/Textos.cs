using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Atividade7
{
    /// <summary>Contas dos exercícios 1 a 3, sem nada de tela.</summary>
    public static class Textos
    {
        public static int ContarEspacos(string frase) { return frase.Count(char.IsWhiteSpace); }

        public static int ContarLetra(string frase, char letra)
        {
            return frase.Count(c => char.ToUpperInvariant(c) == char.ToUpperInvariant(letra));
        }

        /// <summary>Pares de letras iguais seguidas, sem diferenciar maiúscula: "Rr" conta, dois espaços não.</summary>
        public static int ContarParesIguais(string frase)
        {
            int pares = 0;
            for (int i = 0; i < frase.Length - 1; i++)
                if (char.IsLetter(frase[i]) && char.ToUpperInvariant(frase[i]) == char.ToUpperInvariant(frase[i + 1]))
                    pares++;
            return pares;
        }

        /// <summary>H = 1 + 1/2 + 1/3 + ... + 1/n</summary>
        public static double SomaHarmonica(int n)
        {
            if (n <= 0) throw new ArgumentOutOfRangeException("n", "N deve ser maior que zero.");
            double soma = 0;
            for (int i = 1; i <= n; i++) soma += 1.0 / i; // 1.0 e não 1: divisão de inteiros daria 0
            return soma;
        }

        /// <summary>Só letras e números, sem acento e em maiúscula: "Olá, né?" vira "OLANE".</summary>
        public static string Normalizar(string frase)
        {
            StringBuilder limpo = new StringBuilder();
            foreach (char c in frase.Normalize(NormalizationForm.FormD))
                if (char.IsLetterOrDigit(c) && CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    limpo.Append(char.ToUpperInvariant(c));
            return limpo.ToString();
        }

        public static bool EhPalindromo(string frase)
        {
            string limpa = Normalizar(frase);
            return limpa.Length > 0 && limpa.SequenceEqual(limpa.Reverse());
        }
    }
}
