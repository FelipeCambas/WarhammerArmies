using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class UnitDefinition
    {
        public string Id { get; set; } = string.Empty;                // "skeleton_warriors"
        public string Name { get; set; } = string.Empty;              // "Guerreros Esqueleto"
        public UnitCategory Category { get; set; }

        // Costes base
        public int BaseCost { get; set; }                // Coste "de entrada" de la unidad
        public int CostPerModel { get; set; }            // Coste por mini adicional
        public int MinModels { get; set; }               // Tamaño mínimo unidad
        public int MaxModels { get; set; }               // Tamaño máximo (si lo hay)

        // Reglas de construcción adicionales (genéricas, tú las describes en texto)
        public List<string> Tags { get; set; } = new();  // "Infantry", "Undead", etc.
        public string? Notes { get; set; }               // Texto libre que tú rellenes

        // Grupos de opciones (armas, armaduras, grupo de mando, monturas...)
        public List<OptionGroupDefinition> OptionGroups { get; set; } = new();

        // Límites específicos de esta unidad
        public List<UnitConstraint> Constraints { get; set; } = new();
    }
}