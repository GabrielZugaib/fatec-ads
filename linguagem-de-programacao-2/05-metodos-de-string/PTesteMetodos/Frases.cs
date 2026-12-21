using System;
using System.Linq;

namespace PTesteMetodos
{
    /// <summary>Métodos de string dos exercícios 2 a 5, sem nada de tela.</summary>
    public static class Frases
    {
        public static string InserirNoMeio(string texto, string novo)
        {
            return texto.Insert(texto.Length / 2, novo);
        }

        public static string RemoverOcorrencias(string texto, string parte)
        {
            return parte == "" ? texto : texto.Replace(parte, ""); // Replace("") lança ArgumentException
        }

        public static string Inverter(string texto)
        {
            char[] letras = texto.ToCharArray();
            Array.Reverse(letras);
            return new string(letras);
        }

        public static int ContarNumericos(string texto) { return texto.Count(char.IsDigit); }

        public static int ContarLetras(string texto) { return texto.Count(char.IsLetter); }

        /// <summary>Posição do primeiro espaço contando a partir de 1; 0 quando não há espaço.</summary>
        public static int PrimeiroEspaco(string texto)
        {
            for (int i = 0; i < texto.Length; i++)
                if (char.IsWhiteSpace(texto[i])) return i + 1;
            return 0;
        }

        /// <summary>Sorteia entre os dois números, incluindo os dois.</summary>
        public static int Sortear(Random sorteio, int primeiro, int ultimo)
        {
            // Next(a, b) nunca devolve b, daí o "+ 1L"; em long para não estourar no maior int.
            return (int)(primeiro + (long)(sorteio.NextDouble() * ((long)ultimo - primeiro + 1L)));
        }
    }
}
