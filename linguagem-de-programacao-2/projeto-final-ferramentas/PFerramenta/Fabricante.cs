using System.Data;

namespace PFerramenta
{
    internal class Fabricante
    {
        public int IdFabricante { get; set; }
        public string NomeFantasia { get; set; }

        public DataTable Listar()
        {
            return Banco.Listar("FABRICANTE", "SELECT id, nomefantasia FROM FABRICANTE ORDER BY nomefantasia");
        }

        public int Salvar()
        {
            return Banco.Executar("INSERT INTO FABRICANTE (nomefantasia) VALUES (@nome)",
                Banco.Param("@nome", SqlDbType.VarChar, NomeFantasia));
        }

        public int Alterar()
        {
            return Banco.Executar("UPDATE FABRICANTE SET nomefantasia = @nome WHERE id = @id",
                Banco.Param("@nome", SqlDbType.VarChar, NomeFantasia),
                Banco.Param("@id", SqlDbType.Int, IdFabricante));
        }

        public int Excluir()
        {
            return Banco.Executar("DELETE FROM FABRICANTE WHERE id = @id",
                Banco.Param("@id", SqlDbType.Int, IdFabricante));
        }
    }
}
