using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace PMatrizes
{
    /// <summary>
    /// Leitura por InputBox com saída: o InputBox devolve "" no Cancelar, e tratar isso
    /// como "valor inválido" prendia o usuário no laço sem jeito de fechar.
    /// </summary>
    internal static class Entrada
    {
        /// <summary>Texto digitado, ou null quando a pessoa cancela ou deixa vazio.</summary>
        public static string Texto(string pergunta, string titulo)
        {
            string texto = Interaction.InputBox(pergunta, titulo).Trim();
            return texto == "" ? null : texto;
        }

        /// <summary>Pergunta até vir uma nota de 0 a 10. Devolve false quando a pessoa cancela.</summary>
        public static bool Nota(string pergunta, out double nota)
        {
            nota = 0;
            while (true)
            {
                string texto = Texto(pergunta, "Entrada de notas");
                if (texto == null) return false;
                if (double.TryParse(texto, out nota) && nota >= 0 && nota <= 10) return true;
                MessageBox.Show("Nota inválida! Vale de 0 a 10.");
            }
        }
    }
}
