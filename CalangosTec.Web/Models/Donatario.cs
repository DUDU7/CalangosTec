using System.ComponentModel.DataAnnotations;

namespace CalangosTec.Models
{
    public class Donatario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [Display(Name = "Nome do Beneficiário")]
        public string Nome { get; set; }

        [Display(Name = "CPF ou CNPJ")]
        public string Documento { get; set; }

        public string Endereco { get; set; }

        [Display(Name = "Telefone de Contato")]
        public string Telefone { get; set; }
    }
}