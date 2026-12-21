-- Cria o banco do projeto. Rode uma vez no SQL Server (serve o LocalDB, gratuito):
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -i banco.sql
-- Colunas e tamanhos de FERRAMENTA vieram do projeto original; as outras duas tabelas
-- foram montadas a partir do código, porque o banco da faculdade não está mais acessível.
IF DB_ID('LP2') IS NULL CREATE DATABASE LP2;
GO
USE LP2;
GO
CREATE TABLE CATEGORIA (
    id INT IDENTITY PRIMARY KEY,
    descricao VARCHAR(50) NOT NULL
);
CREATE TABLE FABRICANTE (
    id INT IDENTITY PRIMARY KEY,
    nomefantasia VARCHAR(50) NOT NULL
);
CREATE TABLE FERRAMENTA (
    id INT IDENTITY PRIMARY KEY,
    nome VARCHAR(50) NOT NULL,
    distribuicao CHAR(1) NOT NULL CHECK (distribuicao IN ('1', '2', '3', '4')),
    dtcadastro DATETIME NOT NULL,
    siteoficial VARCHAR(200) NOT NULL,
    idcategoria INT NOT NULL REFERENCES CATEGORIA(id),
    idfabricante INT NOT NULL REFERENCES FABRICANTE(id)
);
INSERT INTO CATEGORIA (descricao) VALUES ('Banco de dados'), ('Editor de código');
INSERT INTO FABRICANTE (nomefantasia) VALUES ('Microsoft'), ('JetBrains');
GO
