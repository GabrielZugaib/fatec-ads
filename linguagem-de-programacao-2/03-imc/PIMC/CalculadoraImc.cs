using System;

namespace PIMC
{
    /// <summary>Regra do IMC, sem nada de tela: dá para testar sozinha.</summary>
    public static class CalculadoraImc
    {
        public static double Calcular(double peso, double altura)
        {
            if (peso <= 0 || altura <= 0)
                throw new ArgumentOutOfRangeException("peso", "Peso e altura devem ser maiores que zero.");
            return peso / (altura * altura);
        }

        // Só o limite de cima de cada faixa: assim não sobra buraco entre 24,9 e 25.
        public static string Classificar(double imc)
        {
            if (imc < 18.5) return "MAGREZA, grau 0";
            if (imc < 25) return "NORMAL, grau 0";
            if (imc < 30) return "SOBREPESO, grau I";
            if (imc < 40) return "OBESIDADE, grau II";
            return "OBESIDADE GRAVE, grau III";
        }
    }
}
