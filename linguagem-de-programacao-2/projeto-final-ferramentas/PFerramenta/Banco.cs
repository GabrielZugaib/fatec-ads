using System;
using System.Data;
using System.Data.SqlClient;

namespace PFerramenta
{
    /// <summary>
    /// Único lugar que fala com o SQL Server. Abre e fecha a conexão a cada operação
    /// (o pool do ADO.NET deixa isso barato), então uma queda do banco não inutiliza o programa aberto.
    /// </summary>
    internal static class Banco
    {
        private static string Conexao
        {
            get { return Properties.Settings.Default.LP2ConnectionString; } // vem do App.config
        }

        public static DataTable Listar(string tabela, string sql)
        {
            DataTable dados = new DataTable(tabela);
            using (SqlConnection conexao = new SqlConnection(Conexao))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexao))
            {
                adaptador.FillSchema(dados, SchemaType.Source);
                adaptador.Fill(dados);
            }
            return dados;
        }

        public static int Executar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection conexao = new SqlConnection(Conexao))
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddRange(parametros);
                conexao.Open();
                return comando.ExecuteNonQuery();
            }
        }

        public static SqlParameter Param(string nome, SqlDbType tipo, object valor)
        {
            return new SqlParameter(nome, tipo) { Value = valor ?? DBNull.Value };
        }

        /// <summary>Troca o erro técnico por uma frase que diz o que fazer.</summary>
        public static string Explicar(Exception erro)
        {
            SqlException sql = erro as SqlException;
            if (sql != null && sql.Number == 547)
                return "Este registro está em uso por uma ferramenta. Exclua ou altere a ferramenta antes.";
            if (sql != null && (sql.Number == 2 || sql.Number == 53 || sql.Number == 4060 || sql.Number == 18456 || sql.Number == -1))
                return "Sem acesso ao banco. Confira a conexão no App.config e se o banco.sql já foi executado.\n\n" + erro.Message;
            return erro.Message;
        }
    }
}
