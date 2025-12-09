using System;
using System.Linq;
using BanqueGestion.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BanqueGestion.Web.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            
            if (context.Comptes.Any())
                return;

            var random = new Random();

            for (int i = 1; i <= 10; i++)
            {
                var numeroCompte = i == 1 ? "C00123456" : $"C000000{i:00}";
                var compte = new Compte
                {
                    NumeroCompte = numeroCompte,
                    Titulaire = i == 1 ? "Amadou Diallo" : $"Client {i}",
                    Type = (TypeCompte)random.Next(0, 3),
                    Solde = 0, 
                    DateCreation = DateTime.UtcNow.AddDays(-random.Next(30, 365)),
                    Statut = StatutCompte.Actif,
                    DateDeblocage = null
                };

                
                if (i == 1)
                {
                    compte.Type = TypeCompte.Épargne;
                    compte.DateCreation = new DateTime(2023, 3, 15, 0, 0, 0, DateTimeKind.Utc);
                    compte.Statut = StatutCompte.Débloqué;
                    compte.DateDeblocage = new DateTime(2023, 4, 15, 0, 0, 0, DateTimeKind.Utc);
                }

                context.Comptes.Add(compte);
            }
            context.SaveChanges();

            foreach (var compte in context.Comptes)
            {
                decimal solde = 0;
                int transactionCounter = 100;

                var initialDeposit = new Transaction
                {
                    TransactionId = $"T00{transactionCounter++}",
                    Date = compte.DateCreation,
                    Type = TypeTransaction.Dépôt,
                    Montant = compte.NumeroCompte == "C00123456" ? 750000m : Convert.ToDecimal(random.Next(100000, 500000)),
                    Description = "Dépôt initial",
                    NumeroCompte = compte.NumeroCompte
                };
                solde = initialDeposit.Montant;
                initialDeposit.SoldeApres = solde;
                context.Transactions.Add(initialDeposit);

                int transactionCount = compte.NumeroCompte == "C00123456" ? 4 : random.Next(5, 10);
                
                for (int j = 0; j < transactionCount; j++)
                {
                    bool isDepot = random.Next(0, 2) == 0;
                    decimal montant = isDepot 
                        ? Convert.ToDecimal(random.Next(10000, 200000))
                        : Convert.ToDecimal(random.Next(5000, 150000));
                    
                    if (!isDepot && montant > solde)
                    {
                        montant = solde * 0.7m; 
                    }

                    var transaction = new Transaction
                    {
                        TransactionId = $"T00{transactionCounter++}",
                        Date = compte.DateCreation.AddDays(random.Next(1, 30)),
                        Type = isDepot ? TypeTransaction.Dépôt : TypeTransaction.Retrait,
                        Montant = montant,
                        Description = isDepot 
                            ? (random.Next(0, 2) == 0 ? "Dépôt mensuel" : "Virement salaire")
                            : (random.Next(0, 2) == 0 ? "Retrait guichet" : "Paiement loyer"),
                        NumeroCompte = compte.NumeroCompte
                    };

                    solde = isDepot ? solde + montant : solde - montant;
                    transaction.SoldeApres = solde;
                    context.Transactions.Add(transaction);
                }

                
                if (compte.NumeroCompte == "C00123456")
                {
                    
                    var existingTransactions = context.Transactions.Where(t => t.NumeroCompte == "C00123456");
                    context.Transactions.RemoveRange(existingTransactions);
                    context.SaveChanges();
                    
                    
                    var specificTransactions = new[]
                    {
                        new { Id = "T00119", Date = new DateTime(2023, 3, 15, 0, 0, 0, DateTimeKind.Utc), Type = TypeTransaction.Dépôt, Montant = 750000m, Description = "Dépôt initial", SoldeApres = 750000m },
                        new { Id = "T00120", Date = new DateTime(2023, 3, 20, 0, 0, 0, DateTimeKind.Utc), Type = TypeTransaction.Retrait, Montant = 150000m, Description = "Paiement loyer", SoldeApres = 600000m },
                        new { Id = "T00121", Date = new DateTime(2023, 3, 28, 0, 0, 0, DateTimeKind.Utc), Type = TypeTransaction.Retrait, Montant = 100000m, Description = "Retrait guichet", SoldeApres = 500000m },
                        new { Id = "T00122", Date = new DateTime(2023, 4, 5, 0, 0, 0, DateTimeKind.Utc), Type = TypeTransaction.Dépôt, Montant = 500000m, Description = "Virement salaire", SoldeApres = 1000000m },
                        new { Id = "T00123", Date = new DateTime(2023, 4, 10, 0, 0, 0, DateTimeKind.Utc), Type = TypeTransaction.Dépôt, Montant = 250000m, Description = "Dépôt mensuel", SoldeApres = 1250000m }
                    };

                    decimal currentSolde = 0;
                    foreach (var t in specificTransactions)
                    {
                        var transaction = new Transaction
                        {
                            TransactionId = t.Id,
                            Date = t.Date,
                            Type = t.Type,
                            Montant = t.Montant,
                            Description = t.Description,
                            SoldeApres = t.SoldeApres,
                            NumeroCompte = compte.NumeroCompte
                        };
                        context.Transactions.Add(transaction);
                        currentSolde = t.SoldeApres;
                    }
                    
                    
                    compte.Solde = currentSolde;
                }
                else
                {
                    
                    compte.Solde = solde;
                }
            }

            context.SaveChanges();
        }
    }
}