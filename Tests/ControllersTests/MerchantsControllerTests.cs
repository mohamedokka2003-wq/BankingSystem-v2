using BankingSystem.Domain.Dtos;
using System.Security.Claims;

public class FakeMerchantService : IMerchantService
{
    private readonly List<MerchantReadDto> _merchants = new();

    public MerchantReadDto Create(MerchantCreateDto dto)
    {
        var merchant = new MerchantReadDto
        {
            Id = 1,
            Username = dto.Username,
            Name = dto.Name,
            Email = dto.Email
        };
        _merchants.Add(merchant);
        return merchant;
    }

    public List<MerchantReadDto> GetAll() => _merchants;

    public MerchantReadDto GetById(int id) => _merchants.Find(m => m.Id == id);

    public MerchantReadDto Update(int id, MerchantCreateDto dto)
    {
        var merchant = _merchants.Find(m => m.Id == id);
        if (merchant != null)
        {
            merchant.Username = dto.Username;
            merchant.Name = dto.Name;
            merchant.Email = dto.Email;
        }
        return merchant;
    }

    public void Delete(int id, bool forceDelete)
    {
        var merchant = _merchants.Find(m => m.Id == id);
        if (merchant != null)
            _merchants.Remove(merchant);
    }

    public Merchant? GetAuthenticatedMerchant(ClaimsPrincipal user)
    {
        var username = user.FindFirst("name")?.Value?.ToLower();
        if (string.IsNullOrEmpty(username))
            return null;

        return new Merchant
        {
            Id = 1,
            Username = username,
            Name = "Fake Merchant",
            Email = "fake@example.com",
            Password = "fakepass"
        };
    }
}
