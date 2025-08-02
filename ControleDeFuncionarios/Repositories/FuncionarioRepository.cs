using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entites;
using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace ControleDeFuncionarios.Repositories
{
    public class FuncionarioRepository
    {
        public void ExportarParaBancoDeDados(Funcionario funcionario)
        {
            //mapeando a connection string para o banco de dados
            var connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDFuncionarios;Integrated Security=True;";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Execute("SP_INSERIR_FUNCIONARIO" ,new
                    {
                       
                        @NOME = funcionario.Nome,
                        @CPF =funcionario.Cpf,
                        @DATAADMISSAO = funcionario.DataAdmissao,
                        @LOGRADOURO = funcionario.Endereco.Logradouro,
                        @NUMERO = funcionario.Endereco.Numero,
                        @COMPLEMENTO = funcionario.Endereco.Complemento,
                        @BAIRRO = funcionario.Endereco.Bairro,
                        @CIDADE = funcionario.Endereco.Cidade,
                        @ESTADO = funcionario.Endereco.Estado,
                        @CEP = funcionario.Endereco.Cep
                    },
                    commandType: CommandType.StoredProcedure);

            }
        }
        public void ExportarParaJson(Funcionario funcionario)
        {
            var json = JsonConvert.SerializeObject(funcionario, Formatting.Indented);

            using(var streamWriter = new StreamWriter($"c:\\temp\\funcionario_{funcionario.Id}.json"))
            {
                streamWriter.WriteLine(json);
            }
        }
    }
}
