using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class OptionGroupDefinition
    {
        public string Id { get; set; } = string.Empty;     // "weapons", "command_group"
        public string Name { get; set; } = string.Empty;   // "Armas", "Grupo de mando"

        public OptionSelectionMode SelectionMode { get; set; } = OptionSelectionMode.Multiple;
        public int? MaxSelections { get; set; }            // Sólo para UpToN/ExactlyN

        public List<OptionDefinition> Options { get; set; } = new();
    }

    public class OptionDefinition
    {
        public string Id { get; set; } = string.Empty;     // "shield", "musician"
        public string Name { get; set; } = string.Empty;   // "Escudo", "Músico"

        public OptionType Type { get; set; } = OptionType.GenericUpgrade;

        public int Cost { get; set; }                      // Coste total de la opción
        public bool PerModel { get; set; }                 // true si es coste por mini

        // Para opciones condicionadas (sólo si lleva otra cosa, etc.)
        public List<string> RequiredTags { get; set; } = new();   // Debe tener estos tags
        public List<string> ForbiddenTags { get; set; } = new();  // No puede tener estos tags

        // Para OptionType.MagicItemSlot:
        public int? MagicItemPointsLimit { get; set; }     // p.ej. 50
    }
}
