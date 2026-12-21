using System.Data;

namespace PFerramenta
{
    internal class Categoria
    {
        public int IdCategoria { get; set; }
        public string Descricao { get; set; }

        public DataTable Listar()
        {
            return Banco.Listar("CATEGORIA", "SELECT id, descricao FROM CATEGORIA ORDER BY descricao");
        }

        public int Salvar()
        {
            return Banco.Executar("INSERT INTO CATEGORIA (descricao) VALUES (@descricao)",
                Banco.Param("@descricao", SqlDbType.VarChar, Descricao));
        }

        public int Alterar()
        {
            return Banco.Executar("UPDATE CATEGORIA SET descricao = @descricao WHERE id = @id",
                Banco.Param("@descricao", SqlDbType.VarChar, Descricao),
                Banco.Param("@id", SqlDbType.Int, IdCategoria));
        }

        public int Excluir()
        {
            return Banco.Executar("DELETE FROM CATEGORIA WHERE id = @id",
                Banco.Param("@id", SqlDbType.Int, IdCategoria));
        }
    }
}
