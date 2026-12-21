using System;

namespace PClasses
{
    internal class Mensalista : Empregado
    {
        public double SalarioMensal { get; set; }

        public Mensalista()
        {
        }

        public Mensalista(int matricula, string nome, DateTime entrada, double salario)
        {
            Matricula = matricula;
            NomeEmpregado = nome;
            DataEntradaEmpresa = entrada;
            SalarioMensal = salario;
        }

        public override double SalarioBruto()
        {
            return SalarioMensal;
        }
    }
}
