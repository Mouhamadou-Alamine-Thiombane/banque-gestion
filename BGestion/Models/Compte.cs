using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BanqueGestion.Web.Models
{
    public enum TypeCompte
    {
        Épargne,
        Courant,
        Professionnel
    }

    public enum StatutCompte
    {
        Actif,
        Bloqué,
        [Display(Name = "Débloqué le")]
        Débloqué
    }

    public class Compte
    {
        [Key]
        [Required]
        [StringLength(10)]
        [Display(Name = "N° Compte")]
        public string NumeroCompte { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Titulaire { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Type")]
        public TypeCompte Type { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        [Display(Name = "Solde actuel")]
        public decimal Solde { get; set; }

        [Required]
        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; }

        [Required]
        public StatutCompte Statut { get; set; }

        [Display(Name = "Date de déblocage")]
        public DateTime? DateDeblocage { get; set; }

        
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}