using CRUDProdutos.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUDProdutos.Repositories
{
    /// <summary>
    /// Classe responsavel por gerenciar o acesso aos dados dos produtos.
    /// </summary>
    public class ProdutoRepository
    {
        private string connectionString { get; } = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DBProdutos;Integrated Security=True;";
        public void Inserir(Produto produto)
        {
            var query = @"
                        INSERT INTO PRODUTOS(ID, NOME, QUANTIDADE, DATAHORACADASTRO, PRECO)
                        VALUES(@Id, @Nome, @Quantidade, @DataHoraCadastro, @Preco)
                        ";/*Aqui Inseri na tabela produtos, os campos dentro dos parenteses!*/
            /*E em Values eu escrevo com @ exatamente o nome das Prop da classe produto( ele vai saber que estou falando das prop)*/

            using (var connection = new SqlConnection(connectionString)) /*Aqui com o using eu consigo abrir a conexão e assim que terminar se realizar a inserção de dados, a conexão vai ser cortada*/
            {
                connection.Execute(query, produto);

            }

        }
        public void Alterar(Produto produto) 
        {
          var query =  @"
        UPDATE PRODUTOS SET NOME = @Nome, PRECO = @Preco, QUANTIDADE = @Quantidade
        WHERE ID = @Id
        ";

            using (var connection = new SqlConnection(connectionString)) 
            {
                connection.Execute(query, produto);
            }
        }

        public List<Produto> Ler() 
        {
            var query = @"
                        SELECT * FROM PRODUTOS
                        ORDER BY NOME ASC
                        
";
            using(var connection = new SqlConnection(connectionString))
            {
               return connection.Query<Produto>(query).ToList(); /*Aqui estamos retornando uma consulta de varios produtos (por isso o ToList) */
        }

    }
        public void Deletar(Guid id)
        {
            var query = @"
                DELETE FROM PRODUTOS WHERE ID = @Id
                ";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Execute(query, new { @Id = id });
            }
        }
        
        public Produto? ObterPorId(Guid Id) 
        {
            var query = @"
                    SELECT ID, NOME, QUANTIDADE, DATAHORACADASTRO, PRECO FROM PRODUTOS
                    WHERE ID = @Id
                    Order by NOME ASC
                    ";
            using (var connection = new SqlConnection(connectionString)) 
            { 
                return connection.Query<Produto>(query, new {@Id = Id}).FirstOrDefault(); //Aqui faremos uma consulta pelo ID para retornar o Produto especifico ou retornara um Null pois coloquei ? após o tipo do metodo
            }
        } 
}
}
