using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Entites
{
    public class Funcionario
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MinLength(8, ErrorMessage = "O NOME DO FUNCIONÁRIO DEVE TER NO MÍNIMO {1} CARACTERES.")]
        [Required(ErrorMessage = "POR FAVOR, INFORME O NOME DO FUNCIONÁRIO.")]
        public string Nome { get; set; } = string.Empty;

        [RegularExpression("^[0-9]{11}$", ErrorMessage = "O CPF DEVE CONTER 11 DÍGITOS, SEM PONTOS OU TRAÇOS.")]
        [Required(ErrorMessage = "POR FAVOR, INFORME O CPF DO FUNCIONÁRIO.")]
        public string Cpf { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor, informe a data de admissão")]
        [DataType(DataType.Date, ErrorMessage = "Por favor, informe uma data válida.")]
        public DateTime DataAdmissao { get; set; } = DateTime.Now;

        #region Relacionamentos

        public Endereco Endereco { get; set; } = new();

        #endregion
    }
}
