using BankingSystem.Domain.Dtos;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Infrastructure.Services
{
    public interface ITransactionService
    {
        Transaction? CreateTransaction(Merchant merchant, TransactionCreateDto dto);
        List<TransactionReadDto> GetAllTransactions(Merchant? merchant);
        TransactionReadDto? GetTransactionById(int id, Merchant? merchant);
    }
}
