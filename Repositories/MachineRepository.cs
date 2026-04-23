using System.Text.Json;
using MedicineInventoryApp.Models;

namespace MedicineInventoryApp.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly string _filePath = "Data/medicines.json";
        private readonly SemaphoreSlim _lock = new(1, 1);

        public MedicineRepository()
        {
            Directory.CreateDirectory("Data");

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<Medicine>> GetAllAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<List<Medicine>>(json) ?? new();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task AddAsync(Medicine medicine)
        {
            await _lock.WaitAsync();
            try
            {
                var medicines = await GetAllAsync();
                medicine.Id = medicines.Count == 0 ? 1 : medicines.Max(x => x.Id) + 1;
                medicines.Add(medicine);
                await SaveAsync(medicines);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<bool> SellAsync(int id, int quantity)
        {
            await _lock.WaitAsync();
            try
            {
                var medicines = await GetAllAsync();
                var medicine = medicines.FirstOrDefault(x => x.Id == id);

                if (medicine == null || medicine.Quantity < quantity)
                    return false;

                medicine.Quantity -= quantity;
                await SaveAsync(medicines);

                return true;
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task SaveAsync(List<Medicine> medicines)
        {
            var json = JsonSerializer.Serialize(medicines,
                new JsonSerializerOptions { WriteIndented = true });

            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}