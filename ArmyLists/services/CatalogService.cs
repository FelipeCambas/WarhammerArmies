using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ArmyLists.Modelos;

namespace ArmyLists.services
{
    public class CatalogService
    {
        private readonly string _basePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public CatalogService(string? basePath = null)
        {
            _basePath = basePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "WHFB4");

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            _jsonOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        }

        public EditionConfig LoadEditionConfig()
        {
            var path = "C:\\Users\\Usuario\\source\\repos\\ArmyLists\\ArmyLists\\bin\\Debug\\net8.0-windows\\examples\\edition_config.json";
            //var path = Path.Combine(_basePath, "examples\\edition_config.json");
            if (!File.Exists(path))
                throw new FileNotFoundException("No se encontró edition_config.json", path);

            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<EditionConfig>(json, _jsonOptions);
            if (config == null)
                throw new InvalidOperationException("No se pudo deserializar edition_config.json");

            return config;
        }

        public List<ArmyCatalogue> LoadAllArmies()
        {
            //var armiesPath = Path.Combine(_basePath, "armies");
            var armiesPath = "C:\\Users\\Usuario\\source\\repos\\ArmyLists\\ArmyLists\\bin\\Debug\\net8.0-windows\\examples";
            if (!Directory.Exists(armiesPath))
                throw new DirectoryNotFoundException($"No se encontró carpeta de ejércitos: {armiesPath}");

            var result = new List<ArmyCatalogue>();

            foreach (var file in Directory.EnumerateFiles(armiesPath, "*.json"))
            {
                var json = File.ReadAllText(file);
                var army = JsonSerializer.Deserialize<ArmyCatalogue>(json, _jsonOptions);
                if (army != null)
                    result.Add(army);
            }

            // Ordenamos alfabéticamente por nombre
            return result.OrderBy(a => a.Name).ToList();
        }

        public ArmyCatalogue? LoadArmyById(string id)
        {
            var armies = LoadAllArmies();
            return armies.FirstOrDefault(a => a.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }
    }
}
