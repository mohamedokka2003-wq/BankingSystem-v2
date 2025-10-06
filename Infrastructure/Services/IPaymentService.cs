using BankingSystem.Domain.Dtos;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Services
{
    public interface IPaymentService
    {
        Payment Create(Merchant merchant, PaymentCreateDto dto);
        List<PaymentReadDto> GetAll(Merchant? merchant);
        PaymentReadDto? GetById(int id, Merchant? merchant);
    }
}
