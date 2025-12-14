using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalangosTec.Models
{
    public class Saida
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Descreva o item entregue")]
        [Display(Name = "Item Entregue")]
        public string NomeItem { get; set; } // Ex: Cesta Básica

        [Required]
        [Display(Name = "Quantidade Entregue")]
        public double Quantidade { get; set; }

        [Display(Name = "Data da Entrega")]
        public DateTime DataSaida { get; set; } = DateTime.Now;

        // --- RELACIONAMENTO COM DONATÁRIO ---

        [Display(Name = "Beneficiário (Donatário)")]
        public int DonatarioId { get; set; }

        [ForeignKey("DonatarioId")]
        // ATENÇÃO: O ponto de interrogação (?) evita o erro de validação
        public virtual Donatario? Donatario { get; set; }
    }
}