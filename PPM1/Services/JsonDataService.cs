using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using PPM1.Models;

namespace PPM1.Services
{
    public class JsonDataService
    {
        public async Task<List<Sportsman>> LoadSportsmenAsync()
        {
            try
            {
                // Пробуем загрузить встроенный файл
                using var stream = await FileSystem.OpenAppPackageFileAsync("Data/sportsmen.json");
                using var reader = new StreamReader(stream);
                string json = await reader.ReadToEndAsync();

                var sportsmen = JsonSerializer.Deserialize<List<Sportsman>>(json);
                return sportsmen ?? new List<Sportsman>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки из MauiAsset: {ex.Message}");

                // Если не получилось, пробуем загрузить из локальной папки
                try
                {
                    string localPath = Path.Combine(FileSystem.AppDataDirectory, "sportsmen.json");

                    if (File.Exists(localPath))
                    {
                        string json = await File.ReadAllTextAsync(localPath);
                        var sportsmen = JsonSerializer.Deserialize<List<Sportsman>>(json);
                        return sportsmen ?? new List<Sportsman>();
                    }
                }
                catch (Exception ex2)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки из локальной папки: {ex2.Message}");
                }

                return new List<Sportsman>();
            }
        }

        public async Task<bool> SaveSportsmenAsync(List<Sportsman> sportsmen)
        {
            try
            {
                string localPath = Path.Combine(FileSystem.AppDataDirectory, "sportsmen.json");
                string json = JsonSerializer.Serialize(sportsmen, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(localPath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string GetFilePath()
        {
            return Path.Combine(FileSystem.AppDataDirectory, "sportsmen.json");
        }
    }
}