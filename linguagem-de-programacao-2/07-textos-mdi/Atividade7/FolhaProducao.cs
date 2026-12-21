namespace Atividade7
{
    /// <summary>Salário com adicional por produção: +5% a partir de 100, +10% a partir de 120 e +10% a partir de 150.</summary>
    public static class FolhaProducao
    {
        public const double Teto = 7000;

        public static double SalarioBruto(double salario, double producao, double gratificacao)
        {
            double adicional = 0;
            if (producao >= 100) adicional += 0.05;
            if (producao >= 120) adicional += 0.10;
            if (producao >= 150) adicional += 0.10;

            double bruto = salario + salario * adicional + gratificacao;

            // Só passa do teto quem produziu 150 ou mais e ainda tem gratificação.
            bool podePassarDoTeto = producao >= 150 && gratificacao > 0;
            return bruto > Teto && !podePassarDoTeto ? Teto : bruto;
        }
    }
}
