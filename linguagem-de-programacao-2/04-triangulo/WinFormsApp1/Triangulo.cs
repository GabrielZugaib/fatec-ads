namespace WinFormsApp1
{
    /// <summary>Classifica um triângulo pelos lados. Devolve null quando os lados não fecham.</summary>
    public static class Triangulo
    {
        public static string Classificar(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0) return null;
            if (a + b <= c || a + c <= b || b + c <= a) return null;
            if (a == b && b == c) return "Equilátero";
            if (a == b || b == c || a == c) return "Isósceles";
            return "Escaleno";
        }
    }
}
