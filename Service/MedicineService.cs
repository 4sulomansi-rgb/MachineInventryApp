using MedicineInventoryApp.DTOs;
using MedicineInventoryApp.Models;
using MedicineInventoryApp.Repositories;

namespace MedicineInventoryApp.Services
{
    public class MedicineService
    {
        private readonly IMedicineRepository _repository;

        public MedicineService(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<object>> GetAllAsync()
        {
            var medicines = await _repository.GetAllAsync();

            return medicines.Select(m => new
            {
                m.Id,
                m.FullName,
                m.ExpiryDate,
                m.Quantity,
                m.Price,
                m.Brand,
                IsExpiringSoon = (m.ExpiryDate - DateTime.UtcNow).TotalDays < 30,
                IsLowStock = m.Quantity < 10
            }).Cast<object>().ToList();
        }

        public async Task AddAsync(CreateMedicineDto dto)
        {
            await _repository.AddAsync(new Medicine
            {
                FullName = dto.FullName,
                Notes = dto.Notes,
                ExpiryDate = dto.ExpiryDate,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Brand = dto.Brand
            });
        }

        public async Task<bool> SellAsync(int id, int quantity)
        {
            return await _repository.SellAsync(id, quantity);
        }
    }
}