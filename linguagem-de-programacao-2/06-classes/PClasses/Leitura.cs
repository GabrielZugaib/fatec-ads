using System;
using System.Windows.Forms;

namespace PClasses
{
    /// <summary>Lê campos da tela avisando qual está errado, no lugar do Convert, que derruba o programa.</summary>
    internal static class Leitura
    {
        public static bool Inteiro(TextBox campo, string nome, out int valor)
        {
            return int.TryParse(campo.Text, out valor) && valor >= 0 || Avisar(campo, nome);
        }

        public static bool Numero(TextBox campo, string nome, out double valor)
        {
            return double.TryParse(campo.Text, out valor) && valor >= 0 || Avisar(campo, nome);
        }

        public static bool Data(TextBox campo, string nome, out DateTime valor)
        {
            return DateTime.TryParse(campo.Text, out valor) && valor <= DateTime.Today || Avisar(campo, nome);
        }

        private static bool Avisar(TextBox campo, string nome)
        {
            MessageBox.Show("Valor inválido em: " + nome);
            campo.Focus();
            return false;
        }
    }
}
