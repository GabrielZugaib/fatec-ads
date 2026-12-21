using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PClasses
{
    abstract internal class Empregado
    {
        public static string Empresa = "Apple";
        private int matricula; //Atributo
        private string nomeEmpregado;
        private DateTime dataEntradaEmpresa;

        public int Matricula //Propriedade
        {
            get { return matricula; }
            set { matricula = value; }
        }

        public string NomeEmpregado
        { 
            get { return nomeEmpregado; } 
            set { nomeEmpregado = value; } 
        
        }
        public DateTime DataEntradaEmpresa
        { 
          get { return dataEntradaEmpresa; } 
          set { dataEntradaEmpresa = value; } 
        
        }
        public virtual int TempoTrabalho()
        {
            //Representa um intervalo de tempo
            TimeSpan span = DateTime.Today.Subtract(dataEntradaEmpresa);
            return (span.Days);
        }
        public abstract double SalarioBruto();

        public Empregado() //Constructor
        {
            System.Windows.Forms.MessageBox.Show("Aqui é Empregado");
        }


        
    }
}
