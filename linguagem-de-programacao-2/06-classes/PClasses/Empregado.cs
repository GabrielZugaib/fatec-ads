using System;

namespace PClasses
{
    /// <summary>Classe abstrata: guarda o que todo empregado tem e deixa o salário para as filhas.</summary>
    internal abstract class Empregado
    {
        public const string Empresa = "Apple"; // é da classe, não de cada objeto

        public int Matricula { get; set; }
        public string NomeEmpregado { get; set; }
        public DateTime DataEntradaEmpresa { get; set; }

        public abstract double SalarioBruto();

        /// <summary>Dias desde a entrada na empresa.</summary>
        public virtual int TempoTrabalho()
        {
            return DateTime.Today.Subtract(DataEntradaEmpresa).Days;
        }

        public override string ToString()
        {
            return "Nome: " + NomeEmpregado +
                   "\nMatrícula: " + Matricula +
                   "\nTempo de trabalho: " + TempoTrabalho() + " dias" +
                   "\nSalário bruto: " + SalarioBruto().ToString("N2");
        }
    }
}
