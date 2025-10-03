using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ForSweeft.Task8;

namespace ForSweeft.Tasks.Task8
{
    public class CountryDataFiles
    {

        public static void GenerateCountryDataFiles()
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "C# Console App");
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            var response = client.GetAsync("https://restcountries.com/v3.1/all?fields=name,region,subregion,latlng,area,population")
                                 .GetAwaiter()
                                 .GetResult();

            response.EnsureSuccessStatusCode();

            var json = response.Content.ReadAsStringAsync()
                                       .GetAwaiter()
                                       .GetResult();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var countries = JsonSerializer.Deserialize<List<Country>>(json, options);

            foreach (var country in countries)
            {
                if (string.IsNullOrWhiteSpace(country?.Name?.Common))
                    continue;

                string safeName = string.Concat(country.Name.Common.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"{safeName}.txt";

                string content =
                    $"Region: {country.Region}\n" +
                    $"Subregion: {country.Subregion}\n" +
                    $"Lat/Lng: {(country.LatLng != null ? string.Join(", ", country.LatLng) : "N/A")}\n" +
                    $"Area: {country.Area}\n" +
                    $"Population: {country.Population}\n";

                File.WriteAllText(fileName, content);
            }
        }




    }
}
