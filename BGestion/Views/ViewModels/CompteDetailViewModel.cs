using System;
using System.Collections.Generic;

namespace BanqueGestion.Web.Models.ViewModels
{
    public class CompteDetailViewModel
    {
        public Compte Compte { get; set; } = null!;
        public List<Transaction> Transactions { get; set; } = new();
        public decimal TotalDepots { get; set; }
        public decimal TotalRetraits { get; set; }
        public int NombreTransactions { get; set; }
        public DateTime? DerniereTransactionDate { get; set; }
        public string? FiltreType { get; set; } 
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalPages { get; set; }
    }
}