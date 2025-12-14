using System.ComponentModel.DataAnnotations;

namespace CalangosTec.Models
{
    public class Funcionario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [Display(Name = "Nome do Funcionário")]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Em um sistema real, jamais salvaríamos senha em texto puro. 
        // Vamos usar assim apenas para a estrutura inicial, depois aplicaremos criptografia na fase de Segurança.
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required]
        [Display(Name = "Cargo / Perfil")]
        // Ex: "Administrador" ou "Colaborador"
        public string Perfil { get; set; }
    }
}