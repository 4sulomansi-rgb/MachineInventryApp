using MedicineInventoryApp.Models;

namespace MedicineInventoryApp.Repositories
{
    public interface IMedicineRepository
    {
        Task<List<Medicine>> GetAllAsync();
        Task AddAsync(Medicine medicine);
        Task<bool> SellAsync(int id, int quantity);
    }
}