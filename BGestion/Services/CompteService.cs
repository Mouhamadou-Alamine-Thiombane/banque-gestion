using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BanqueGestion.Web.Data;
using BanqueGestion.Web.Models;
using BanqueGestion.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BanqueGestion.Web.Services
{
    public interface ICompteService
    {
        Task<Compte?> GetCompteAsync(string numeroCompte);
        Task<CompteDetailViewModel> GetCompteDetailsAsync(string numeroCompte, string? filtreType, int page);
    }

    public class CompteService : ICompteService
    {
        private readonly ApplicationDbContext _context;

        public CompteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Compte?> GetCompteAsync(string numeroCompte)
        {
            return await _context.Comptes
                .FirstOrDefaultAsync(c => c.NumeroCompte == numeroCompte);
        }

        public async Task<CompteDetailViewModel> GetCompteDetailsAsync(string numeroCompte, string? filtreType, int page)
        {
            var compte = await _context.Comptes
                .FirstOrDefaultAsync(c => c.NumeroCompte == numeroCompte);

            if (compte == null)
                throw new ArgumentException("Compte non trouvé");

            var query = _context.Transactions
                .Where(t => t.NumeroCompte == numeroCompte);

            
            if (!string.IsNullOrEmpty(filtreType))
            {
                if (filtreType == "Dépôt")
                    query = query.Where(t => t.Type == TypeTransaction.Dépôt);
                else if (filtreType == "Retrait")
                    query = query.Where(t => t.Type == TypeTransaction.Retrait);
            }

            
            var totalDepots = await query
                .Where(t => t.Type == TypeTransaction.Dépôt)
                .SumAsync(t => t.Montant);

            var totalRetraits = await query
                .Where(t => t.Type == TypeTransaction.Retrait)
                .SumAsync(t => t.Montant);

            var nombreTransactions = await query.CountAsync();

            var derniereTransaction = await query
                .OrderByDescending(t => t.Date)
                .FirstOrDefaultAsync();

            // Pagination
            var pageSize = 5;
            var totalTransactions = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalTransactions / (double)pageSize);

            page = Math.Max(1, Math.Min(page, totalPages));

            var transactions = await query
                .OrderByDescending(t => t.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new CompteDetailViewModel
            {
                Compte = compte,
                Transactions = transactions,
                TotalDepots = totalDepots,
                TotalRetraits = totalRetraits,
                NombreTransactions = nombreTransactions,
                DerniereTransactionDate = derniereTransaction?.Date,
                FiltreType = filtreType,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }
    }
}