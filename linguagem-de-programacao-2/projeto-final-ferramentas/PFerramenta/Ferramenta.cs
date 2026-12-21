using System;
using System.Data;
using System.Data.SqlClient;

namespace PFerramenta
{
    internal class Ferramenta
    {
        public int IdFerramenta { get; set; }
        public string Nome { get; set; }
        public char Distribuicao { get; set; }
        public DateTime DtCadastro { get; set; }
        public string SiteOficial { get; set; }
        public int IdCategoria { get; set; }
        public int IdFabricante { get; set; }

        public DataTable Listar()
        {
            return Banco.Listar("FERRAMENTA",
                "SELECT id, nome, distribuicao, dtcadastro, siteoficial, idcategoria, idfabricante FROM FERRAMENTA ORDER BY nome");
        }

        public int Salvar()
        {
            return Banco.Executar(
                "INSERT INTO FERRAMENTA (nome, distribuicao, dtcadastro, siteoficial, idcategoria, idfabricante) " +
                "VALUES (@nome, @distribuicao, @dtcadastro, @siteoficial, @idcategoria, @idfabricante)",
                Campos());
        }

        public int Alterar()
        {
            SqlParameter[] campos = Campos();
            Array.Resize(ref campos, campos.Length + 1);
            campos[campos.Length - 1] = Banco.Param("@id", SqlDbType.Int, IdFerramenta);
            return Banco.Executar(
                "UPDATE FERRAMENTA SET nome = @nome, distribuicao = @distribuicao, dtcadastro = @dtcadastro, " +
                "siteoficial = @siteoficial, idcategoria = @idcategoria, idfabricante = @idfabricante WHERE id = @id",
                campos);
        }

        public int Excluir()
        {
            return Banco.Executar("DELETE FROM FERRAMENTA WHERE id = @id",
                Banco.Param("@id", SqlDbType.Int, IdFerramenta));
        }

        private SqlParameter[] Campos()
        {
            return new[]
            {
                Banco.Param("@nome", SqlDbType.VarChar, Nome),
                Banco.Param("@distribuicao", SqlDbType.Char, Distribuicao),
                Banco.Param("@dtcadastro", SqlDbType.DateTime, DtCadastro),
                Banco.Param("@siteoficial", SqlDbType.VarChar, SiteOficial),
                Banco.Param("@idcategoria", SqlDbType.Int, IdCategoria),
                Banco.Param("@idfabricante", SqlDbType.Int, IdFabricante)
            };
        }
    }
}
