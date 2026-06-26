using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using PharmacyApi.Models;

namespace PharmacyApi.Services
{
    public class JsonMedicineRepository
    {
        private readonly string _filePath;
        private readonly string _seedFilePath;
        private readonly object _lock = new object();

        public JsonMedicineRepository()
        {
            _filePath = Path.Combine(AppContext.BaseDirectory, "medicines.json");
            _seedFilePath = Path.Combine(AppContext.BaseDirectory, "medicines.seed.json");
            EnsureFileExists();
        }

        private void EnsureFileExists()
        {
            if (!File.Exists(_filePath))
            {
                lock (_lock)
                {
                    if (!File.Exists(_filePath))
                    {
                        if (File.Exists(_seedFilePath))
                        {
                            File.Copy(_seedFilePath, _filePath, overwrite: true);
                        }
                        else
                        {
                            File.WriteAllText(_filePath, "[]");
                        }
                    }
                }
            }
        }

        public Task<List<Medicine>> GetAllAsync(string search = null)
        {
            lock (_lock)
            {
                var json = File.ReadAllText(_filePath);
                var items = JsonSerializer.Deserialize<List<Medicine>>(json) ?? new List<Medicine>();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    items = items.Where(i => i.FullName != null && i.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                return Task.FromResult(items);
            }
        }

        public Task AddAsync(Medicine item)
        {
            lock (_lock)
            {
                var list = JsonSerializer.Deserialize<List<Medicine>>(File.ReadAllText(_filePath)) ?? new List<Medicine>();
                item.Id = Guid.NewGuid();
                list.Add(item);
                var serialized = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, serialized);
                return Task.CompletedTask;
            }
        }
    }
}
