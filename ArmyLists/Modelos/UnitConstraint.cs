using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public enum UnitConstraintType
    {
        MaxPerArmy,       // Máximo X veces en el ejército
        Unique,           // 0–1 por ejército
        MinPerArmy        // Mínimo X
    }

    public class UnitConstraint
    {
        public UnitConstraintType Type { get; set; }
        public int Value { get; set; } = 1; // p.ej. 1 = Unique, 3 = Max 3 por ejército
    }
}
