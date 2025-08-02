using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleDeFuncionarios.Entites;
using ControleDeFuncionarios.Repositories;

namespace ControleDeFuncionarios.Controllers
{
    public class FuncionarioController
    {
        public void CadastrarFuncionario()
        {
            Console.WriteLine("\n**** CADASTRO DE FUNCIONÁRIO: ****\n");

            var funcionario =new Funcionario();

            Console.Write("INFORME O NOME DO FUNCIONÁRIO.........................:");
            funcionario.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME O CPF DO FUNCIONÁRIO..........................:");
            funcionario.Cpf = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME A DATA DE ADMISSÃO DO FUNCIONÁRIO (dd/MM/yyy)..:");
            var data = Console.ReadLine() ?? string.Empty;

            if (DateTime.TryParseExact(data, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dataAdmissao))
            {
                funcionario.DataAdmissao = dataAdmissao;
            }
            else
            {
                Console.WriteLine("\nData de admissão inválida.");
                return; //Finalizar o método
            }

            Console.Write("INFORME O LOGRADOURO DO ENDEREÇO DO FUNCIONÁRIO.......:");
            funcionario.Endereco.Logradouro = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME O NÚMERO DO ENDEREÇO DO FUNCIONÁRIO...........:");
            funcionario.Endereco.Numero = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME O BAIRRO DO ENDEREÇO DO FUNCIONÁRIO............:");
            funcionario.Endereco.Bairro = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME A CIDADE DO ENDEREÇO DO FUNCIONÁRIO............:");
            funcionario.Endereco.Cidade = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME O ESTADO DO ENDEREÇO DO FUNCIONÁRIO............:");
            funcionario.Endereco.Estado = Console.ReadLine() ?? string.Empty;

            Console.Write("INFORME O CEP DO ENDEREÇO DO FUNCIONÁRIO...............:");
            funcionario.Endereco.Cep = Console.ReadLine() ?? string.Empty;


            #region Validar Dados

            var result = new List<ValidationResult>();
            var context = new ValidationContext(funcionario);
            var isValid = Validator.TryValidateObject(funcionario, context, result);

            if (!isValid)
            {
                foreach (var item in result)
                {
                    Console.WriteLine("\n" + item.ErrorMessage);
                }

                return;
            }

            #endregion

            #region Exportar os dados

            var funcionarioRepository = new FuncionarioRepository();
            funcionarioRepository.ExportarParaBancoDeDados(funcionario);
            funcionarioRepository.ExportarParaJson(funcionario);

            Console.WriteLine("\nDADOS DO FUNCIONÁRIO CADASTRADOS COM SUCESSO!\n");
            #endregion





        }
    }
}
