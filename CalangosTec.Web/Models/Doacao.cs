using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalangosTec.Models
{
    public class Doacao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Descreva o item doado")]
        [Display(Name = "Nome do Item / Descrição")]
        public string NomeItem { get; set; } // Ex: Cesta Básica, Roupas, Dinheiro

        [Required]
        public double Quantidade { get; set; }

        [Display(Name = "Data da Doação")]
        public DateTime DataDoacao { get; set; } = DateTime.Now;

        // --- O SEGREDO DO RELACIONAMENTO ESTÁ AQUI ---

        // 1. A chave estrangeira (o número do ID do doador no banco)
        [Display(Name = "Doador")]
        public int DoadorId { get; set; }

        // 2. A propriedade de navegação (Permite acessar os dados do Doador: Doacao.Doador.Nome)
        [ForeignKey("DoadorId")]
        public virtual Doador? Doador { get; set; }
    }
}