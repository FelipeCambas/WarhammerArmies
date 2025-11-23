using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class ArmyCatalogue
    {
        public string Id { get; set; } = string.Empty;     // "undead_whfb4"
        public string Name { get; set; } = string.Empty;   // "No Muertos"
        public string EditionId { get; set; } = "WHFB4";

        // Aquí puedes sobreescribir los límites de categorías para este ejército concreto
        public List<ArmyCategoryLimit> CategoryLimits { get; set; } = new();

        // Unidades que este ejército puede incluir
        public List<UnitDefinition> Units { get; set; } = new();

        // Más adelante: acceso a objetos mágicos específicos de este ejército
        public List<string> AllowedMagicItemGroupIds { get; set; } = new();
    }

    public enum UnitCategory
    {
        Character,
        Core,
        Special,
        Rare,
        WarMachine,
        Monster,
        // etc. (si 4ª usa otras, añadimos)
    }

    public enum OptionSelectionMode
    {
        Single,      // Elige 1
        Multiple,    // Elige varias sin límite
        UpToN,       // Hasta N
        ExactlyN     // Exactamente N
    }

    public enum OptionType
    {
        GenericUpgrade,   // +X puntos por algo genérico (ej: “Escudo”)
        CommandGroup,     // Músico, Porta, Campeón
        Weapon,
        Armour,
        Mount,
        MagicItemSlot     // “Puede escoger objetos mágicos hasta X puntos”
    }

}
