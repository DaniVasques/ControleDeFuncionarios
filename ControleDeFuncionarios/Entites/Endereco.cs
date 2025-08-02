using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Entites
{
    public class Endereco
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage ="POR FAVOR, INFORME O LOUGADOURO.")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O NÚMERO DO ENDEREÇO.")]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O COMPLEMENTO DO ENDEREÇO OU UM PONTO DE REFERÊNCIA.")]
        public string Complemento { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O BAIRRO.")]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O CIDADE.")]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O ESTADO.")]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "POR FAVOR, INFORME O CEP.")]
        public string Cep { get; set; } = string.Empty;
       



    }
}
