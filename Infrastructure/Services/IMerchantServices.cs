using BankingSystem.Domain.Dtos;
using System.Security.Claims;

public interface IMerchantService
{
    MerchantReadDto Create(MerchantCreateDto dto);
    List<MerchantReadDto> GetAll();
    MerchantReadDto GetById(int id);
    MerchantReadDto Update(int id, MerchantCreateDto dto);
    void Delete(int id, bool forceDelete);
    Merchant? GetAuthenticatedMerchant(ClaimsPrincipal user);

}