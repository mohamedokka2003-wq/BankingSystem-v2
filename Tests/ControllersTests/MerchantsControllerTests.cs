using BankingSystem.API.Controllers;
using BankingSystem.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;
using Xunit;

namespace BankingSystem.Tests.Controllers
{
    public class MerchantsControllerTests
    {
        private readonly MerchantsController _controller;

        public MerchantsControllerTests()
        {
            var fakeService = new FakeMerchantService();
            var logger = NullLogger<MerchantsController>.Instance;
            _controller = new MerchantsController(fakeService, logger);
        }

        [Fact]
        public void CreateMerchant_ShouldReturnMerchant()
        {
            var dto = new MerchantCreateDto
            {
                Username = "merchant1",
                Name = "Test Merchant",
                Email = "test@example.com"
            };

            var result = _controller.CreateMerchant(dto) as OkObjectResult;
            var merchant = result?.Value as MerchantReadDto;

            Assert.NotNull(merchant);
            Assert.Equal("merchant1", merchant.Username);
        }

        [Fact]
        public void GetMerchants_ShouldReturnList()
        {
            _controller.CreateMerchant(new MerchantCreateDto
            {
                Username = "merchant2",
                Name = "Merchant Two",
                Email = "two@example.com"
            });

            var result = _controller.GetMerchants() as OkObjectResult;
            var merchants = result?.Value as List<MerchantReadDto>;

            Assert.NotNull(merchants);
            Assert.Single(merchants);
        }

        [Fact]
        public void GetMerchantById_ShouldReturnCorrectMerchant()
        {
            var created = _controller.CreateMerchant(new MerchantCreateDto
            {
                Username = "merchant3",
                Name = "Merchant Three",
                Email = "three@example.com"
            }) as OkObjectResult;

            var merchant = created?.Value as MerchantReadDto;

            var result = _controller.GetMerchantById(merchant.Id) as OkObjectResult;
            var fetched = result?.Value as MerchantReadDto;

            Assert.NotNull(fetched);
            Assert.Equal("merchant3", fetched.Username);
        }

        [Fact]
        public void UpdateMerchant_ShouldModifyData()
        {
            var created = _controller.CreateMerchant(new MerchantCreateDto
            {
                Username = "merchant4",
                Name = "Merchant Four",
                Email = "four@example.com"
            }) as OkObjectResult;

            var merchant = created?.Value as MerchantReadDto;

            var updateDto = new MerchantCreateDto
            {
                Username = "updatedMerchant",
                Name = "Updated Name",
                Email = "updated@example.com"
            };

            var result = _controller.UpdateMerchant(merchant.Id, updateDto) as OkObjectResult;
            var updated = result?.Value as MerchantReadDto;

            Assert.NotNull(updated);
            Assert.Equal("updatedMerchant", updated.Username);
        }

        [Fact]
        public void DeleteMerchant_ShouldRemoveFromList()
        {
            var created = _controller.CreateMerchant(new MerchantCreateDto
            {
                Username = "merchant5",
                Name = "Merchant Five",
                Email = "five@example.com"
            }) as OkObjectResult;

            var merchant = created?.Value as MerchantReadDto;

            var result = _controller.DeleteMerchant(merchant.Id, false) as NoContentResult;
            var all = _controller.GetMerchants() as OkObjectResult;
            var merchants = all?.Value as List<MerchantReadDto>;

            Assert.Equal(204, result?.StatusCode);
            Assert.Empty(merchants);
        }
    }

    public class FakeMerchantService : IMerchantService
    {
        private readonly List<MerchantReadDto> _merchants = new();
        private int _idCounter = 1;

        public MerchantReadDto Create(MerchantCreateDto dto)
        {
            var merchant = new MerchantReadDto
            {
                Id = _idCounter++,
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
}