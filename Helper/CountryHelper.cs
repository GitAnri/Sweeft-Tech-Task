using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace TeacherInfoApp
{
    public static class CountryHelper
    {
        public static async Task GenerateCountryDataFiles()
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            string url = "https://restcountries.com/v3.1/all?fields=name,region,subregion,latlng,area,population";

            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);

            string folder = "CountryFiles";
            Directory.CreateDirectory(folder);

            foreach (var country in doc.RootElement.EnumerateArray())
            {
                string name = country.GetProperty("name").GetProperty("common").GetString() ?? "Unknown";
                string region = country.TryGetProperty("region", out var reg) ? reg.GetString() ?? "Unknown" : "Unknown";
                string subregion = country.TryGetProperty("subregion", out var sub) ? sub.GetString() ?? "Unknown" : "Unknown";
                string latlng = country.TryGetProperty("latlng", out var ll) && ll.ValueKind == JsonValueKind.Array
                    ? string.Join(", ", ll.EnumerateArray().Select(x => x.ToString()))
                    : "Unknown";
                string area = country.TryGetProperty("area", out var a) ? a.ToString() : "Unknown";
                string population = country.TryGetProperty("population", out var p) ? p.ToString() : "Unknown";

                string content = $"Region: {region}\nSubregion: {subregion}\nLatLng: {latlng}\nArea: {area}\nPopulation: {population}";

                string safeName = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
                string fileName = Path.Combine(folder, $"{safeName}.txt");

                await File.WriteAllTextAsync(fileName, content);
            }

            Console.WriteLine("Country files generated successfully!");
        }
    }
}