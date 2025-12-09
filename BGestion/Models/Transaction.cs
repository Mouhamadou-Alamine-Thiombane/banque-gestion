using System;
using System.ComponentModel.DataAnnotations;

namespace BanqueGestion.Web.Models
{
    public enum TypeTransaction
    {
        Dépôt,
        Retrait
    }

    public class Transaction
    {
        [Key]
        [Required]
        [StringLength(10)]
        [Display(Name = "ID")]
        public string TransactionId { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Display(Name = "Type")]
        public TypeTransaction Type { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Montant { get; set; }

        [Required]
        [Display(Name = "Solde après")]
        public decimal SoldeApres { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        // Foreign key
        [Required]
        [StringLength(10)]
        public string NumeroCompte { get; set; } = string.Empty;

        
        public virtual Compte Compte { get; set; } = null!;
    }
}