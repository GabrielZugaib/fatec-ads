namespace PClasses
{
    internal class Horista : Empregado
    {
        public double SalarioHora { get; set; }
        public double NumeroHora { get; set; }
        public int DiasFalta { get; set; }

        public override double SalarioBruto()
        {
            return SalarioHora * NumeroHora;
        }

        public override int TempoTrabalho()
        {
            return base.TempoTrabalho() - DiasFalta; // reaproveita a conta da classe mãe
        }
    }
}
