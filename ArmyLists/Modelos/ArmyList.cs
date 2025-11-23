using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class ArmyList
    {
        public string Name { get; set; } = string.Empty;
        public string Faction { get; set; } = string.Empty;  // Condes Vampiro, Altos Elfos, etc.
        public int PointsLimit { get; set; }

        public List<UnitEntry> Units { get; set; } = new();
        public int TotalPoints => Units.Sum(u => u.TotalPoints);
    }

    public class UnitEntry
    {
        public string Name { get; set; } = string.Empty;      // Esqueletos, Nigromante, etc.
        public string Category { get; set; } = string.Empty;  // Comandante, Héroe, Básica, Especial, Singular...
        public int BaseCost { get; set; }                     // Coste mínimo de la unidad
        public int Models { get; set; }                       // Nº miniaturas
        public int CostPerModel { get; set; }                 // Coste por mini si aplica

        public List<UnitOption> Options { get; set; } = new();
        public int OptionsCost => Options.Where(o => o.Selected).Sum(o => o.Cost);

        public int TotalPoints => BaseCost + Models * CostPerModel + OptionsCost;
    }

    public class UnitOption
    {
        public string Name { get; set; } = string.Empty;  // Estandarte mágico, arma adicional, etc.
        public int Cost { get; set; }
        public bool Selected { get; set; }
    }
}
