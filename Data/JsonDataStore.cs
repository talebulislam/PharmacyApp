using System.Text.Json;
using PharmacyApp.Models;

namespace PharmacyApp.Data
{
    public class JsonDataStore
    {
        private readonly string _medicinesPath;
        private readonly string _salesPath;
        private readonly JsonSerializerOptions _options;

        public JsonDataStore(IWebHostEnvironment env)
        {
            var dataDir = Path.Combine(env.ContentRootPath, "Data");
            Directory.CreateDirectory(dataDir);
            _medicinesPath = Path.Combine(dataDir, "medicines.json");
            _salesPath = Path.Combine(dataDir, "sales.json");
            _options = new JsonSerializerOptions { WriteIndented = true };

            // Seed data if files don't exist
            if (!File.Exists(_medicinesPath))
                SeedMedicines();
            if (!File.Exists(_salesPath))
                File.WriteAllText(_salesPath, "[]");
        }

        // Medicines
        public List<Medicine> GetMedicines()
        {
            var json = File.ReadAllText(_medicinesPath);
            return JsonSerializer.Deserialize<List<Medicine>>(json, _options) ?? new();
        }

        public Medicine? GetMedicine(string id) =>
            GetMedicines().FirstOrDefault(m => m.Id == id);

        public Medicine AddMedicine(Medicine medicine)
        {
            medicine.Id = Guid.NewGuid().ToString();
            var list = GetMedicines();
            list.Add(medicine);
            Save(_medicinesPath, list);
            return medicine;
        }

        public Medicine? UpdateMedicine(string id, Medicine updated)
        {
            var list = GetMedicines();
            var idx = list.FindIndex(m => m.Id == id);
            if (idx < 0) return null;
            updated.Id = id;
            list[idx] = updated;
            Save(_medicinesPath, list);
            return updated;
        }

        public bool DeleteMedicine(string id)
        {
            var list = GetMedicines();
            var item = list.FirstOrDefault(m => m.Id == id);
            if (item == null) return false;
            list.Remove(item);
            Save(_medicinesPath, list);
            return true;
        }

        // Sales
        public List<SaleRecord> GetSales()
        {
            var json = File.ReadAllText(_salesPath);
            return JsonSerializer.Deserialize<List<SaleRecord>>(json, _options) ?? new();
        }

        public SaleRecord? RecordSale(SaleRecord sale)
        {
            var medicines = GetMedicines();
            var medicine = medicines.FirstOrDefault(m => m.Id == sale.MedicineId);
            if (medicine == null || medicine.Quantity < sale.QuantitySold) return null;

            // Deduct stock
            medicine.Quantity -= sale.QuantitySold;
            Save(_medicinesPath, medicines);

            // Persist sale
            sale.Id = Guid.NewGuid().ToString();
            sale.MedicineName = medicine.FullName;
            sale.PricePerUnit = medicine.Price;
            sale.TotalAmount = medicine.Price * sale.QuantitySold;
            sale.SaleDate = DateTime.UtcNow;

            var sales = GetSales();
            sales.Add(sale);
            Save(_salesPath, sales);
            return sale;
        }

        // Helpers
        private void Save<T>(string path, T data) =>
            File.WriteAllText(path, JsonSerializer.Serialize(data, _options));

        private void SeedMedicines()
        {
            var seed = new List<Medicine>
            {
                new() { Id = Guid.NewGuid().ToString(), FullName = "Paracetamol 500mg", Brand = "Calpol", Notes = "Common pain reliever and fever reducer", ExpiryDate = DateTime.UtcNow.AddDays(20), Quantity = 250, Price = 5.99m },
                new() { Id = Guid.NewGuid().ToString(), FullName = "Amoxicillin 250mg", Brand = "Amoxil", Notes = "Broad-spectrum antibiotic", ExpiryDate = DateTime.UtcNow.AddDays(180), Quantity = 8, Price = 12.49m },
                new() { Id = Guid.NewGuid().ToString(), FullName = "Ibuprofen 400mg", Brand = "Brufen", Notes = "Anti-inflammatory, pain relief", ExpiryDate = DateTime.UtcNow.AddDays(365), Quantity = 120, Price = 7.25m },
                new() { Id = Guid.NewGuid().ToString(), FullName = "Cetirizine 10mg", Brand = "Zyrtec", Notes = "Antihistamine for allergies", ExpiryDate = DateTime.UtcNow.AddDays(15), Quantity = 5, Price = 8.99m },
                new() { Id = Guid.NewGuid().ToString(), FullName = "Metformin 500mg", Brand = "Glucophage", Notes = "For type 2 diabetes management", ExpiryDate = DateTime.UtcNow.AddDays(270), Quantity = 300, Price = 9.75m },
                new() { Id = Guid.NewGuid().ToString(), FullName = "Omeprazole 20mg", Brand = "Prilosec", Notes = "Proton pump inhibitor for acid reflux", ExpiryDate = DateTime.UtcNow.AddDays(90), Quantity = 3, Price = 14.50m },
            };
            Save(_medicinesPath, seed);
        }
    }
}
