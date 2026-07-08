using CRUDProdutos.Entities;
using CRUDProdutos.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace CRUDProdutos.Controller
{
    public class ProdutoController
    {
        private void ObterDadosProdutos() 
        {
            var produto = new Produto();
            var produtoRepository = new ProdutoRepository();

            Console.WriteLine("\tEntrada de dados do Produto");
            Console.Write("\n\tFavor entrar com Nome do Produto:");
            produto.Nome = Console.ReadLine() ?? string.Empty;
            Console.Clear();

            Console.Write("\n\tFavor entrar com a Quantidade do Produto:");
            produto.Quantidade = int.Parse(Console.ReadLine() ?? string.Empty);
            Console.Clear();

            Console.Write("\n\tFavor entrar com o Preço do Produto:");
            produto.Preco = decimal.Parse(Console.ReadLine() ?? string.Empty);
            Console.Clear();

            Console.WriteLine("Muito Obrigado pelos Dados, estamos salvando No Banco de Dados!");
            produtoRepository.Inserir(produto);
            Console.ReadKey();
        }
        public void GerenciarProdutos()
        {
            var produto = new Produto();
            var produtoRepository = new ProdutoRepository();

            Console.WriteLine("\tSistema de Controle de Produto!\n");
            Console.WriteLine("\t(1) CADASTRAR PRODUTO");
            Console.WriteLine("\t(2) ATUALIZAR PRODUTO");
            Console.WriteLine("\t(3) EXCLUIR PRODUTO");
            Console.WriteLine("\t(4) CONSULTAR PRODUTOs");
            Console.WriteLine("\t(5) CONSULTAR PRODUTO POR ID");


            Console.Write("\n\tFavor entrar com a opção desejada:");
            var resultado = Console.ReadLine() ?? string.Empty;

            switch (resultado) 
            {
                case "1": ObterDadosProdutos(); break;
                case "2": AtualizarProduto(); break;
                case "3": ExcluirProduto(); break;
                case "4": ConsultarProduto(); break;
                case "5": ConsultarProdutoId(); break;

                default:
                    Console.WriteLine("Opção Inválida!");
                    break;
            }
            Console.WriteLine("Deseja Executar outra Operação? (S/N)");
            var confirmacao = Console.ReadLine() ?? string.Empty;

            if (confirmacao.ToLower() == "s")
            {
                Console.Clear();
                GerenciarProdutos();
            }
            else 
            {
                Console.Clear();
                Console.WriteLine("Fim Do Programa"); 
            }

        }
        private void AtualizarProduto()
        {
            var produtoRepository = new ProdutoRepository();

            Console.WriteLine("\tAtualização de dados do Produto");

            Console.Write("\n\tFavor entrar com o ID do Produto:");
            var Id = Guid.Parse(Console.ReadLine() ?? string.Empty);
            Console.Clear();

            var produto = produtoRepository.ObterPorId(Id);
            if (produto != null)
            {
                Console.WriteLine("Qual é o Nome:");
                produto.Nome = Console.ReadLine() ?? string.Empty;
                Console.WriteLine("Qual é a Quantidade:");
                produto.Quantidade = int.Parse(Console.ReadLine() ?? string.Empty);

                Console.WriteLine("Qual é o Preço:");
                produto.Preco = decimal.Parse(Console.ReadLine() ?? string.Empty);

                produtoRepository.Alterar(produto);
                Console.WriteLine("Muito Obrigado pelos Dados, estamos atualizando No Banco de Dados!");
                Console.ReadKey();
            }
            else {
                Console.WriteLine("Produto não encontrado, favor tentar novamente!");
                GerenciarProdutos();
            }


        }
        private void ExcluirProduto()
        {
            var produtoRepository = new ProdutoRepository();
            
            Console.WriteLine("\tExclusão de dados do Produto");
            Console.Write("\n\tFavor entrar com o ID do Produto:");
            var Id = Guid.Parse(Console.ReadLine() ?? string.Empty);
            
            var produto = produtoRepository.ObterPorId(Id);
            if (produto != null)
            {
                produtoRepository.Deletar(Id);
                Console.WriteLine("Muito Obrigado, estamos Deletando do Banco de Dados!");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Produto não encontrado, favor tentar novamente!");
                GerenciarProdutos();
            }
        }
        private void ConsultarProdutoId()
        {
            var produtoRepository = new ProdutoRepository();
            Console.WriteLine("\tConsulta de dados do Produto");
            Console.Write("\n\tFavor entrar com o ID do Produto:");
            var id = Guid.Parse(Console.ReadLine() ?? string.Empty);
            Console.Clear();
            var produto = produtoRepository.ObterPorId(id);
            if (produto != null)
            {
                Console.WriteLine($"ID: {produto.Id}");
                Console.WriteLine($"Nome: {produto.Nome}");
                Console.WriteLine($"Quantidade: {produto.Quantidade}");
                Console.WriteLine($"Preço: {produto.Preco}");
                Console.WriteLine($"Data e Hora de Cadastro: {produto.DataHoraCadastro}");
            }
            else
            {
                Console.WriteLine("Produto não encontrado!");
            }
            Console.ReadKey();
        }

        private void ConsultarProduto() 
        {
            var produtoRepository = new ProdutoRepository();
            var produto = produtoRepository.Ler();
            Console.WriteLine("Iniciando Consulta de Produto");
            foreach (var item in produto)
            {
                Console.WriteLine($"ID: {item.Id}");
                Console.WriteLine($"Nome: {item.Nome}");
                Console.WriteLine($"Quantidade: {item.Quantidade}");
                Console.WriteLine($"Preço: {item.Preco}");
                Console.WriteLine($"Data e Hora de Cadastro: {item.DataHoraCadastro}");
                Console.WriteLine("--------------------------------------------------");
            }


            Console.WriteLine("Aqui está uma Lista com diversos Produtos");
            
        }
    }
}
