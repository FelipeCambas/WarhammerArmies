using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class EditionConfig
    {
        public string Id { get; set; } = "WHFB4";
        public string Name { get; set; } = "Warhammer Fantasy Battles 4ª edición";

        // Por ejemplo, límite de puntos típico
        public int DefaultPointsLimit { get; set; } = 2000;

        // Porcentajes por categoría (se pueden ajustar por ejército si hace falta)
        public List<ArmyCategoryLimit> CategoryLimits { get; set; } = new();
    }

    public class ArmyCategoryLimit
    {
        public string CategoryId { get; set; } = string.Empty; // "Character", "Core", "Special", "Rare", etc.
        public int? MinPercent { get; set; } // null si no aplica
        public int? MaxPercent { get; set; }
    }
}
