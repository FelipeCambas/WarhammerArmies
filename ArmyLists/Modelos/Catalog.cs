using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ArmyLists.Modelos
{
    public class Catalog
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum UnitCategory
        {
            Character,
            Core,
            Special,
            Rare,
            WarMachine,
            Monster
        }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum OptionSelectionMode
        {
            Single,
            Multiple,
            UpToN,
            ExactlyN
        }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum OptionType
        {
            GenericUpgrade,
            CommandGroup,
            Weapon,
            Armour,
            Mount,
            MagicItemSlot
        }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum UnitConstraintType
        {
            MaxPerArmy,
            Unique,
            MinPerArmy
        }

        public class EditionConfig
        {
            public string Id { get; set; } = "WHFB4";
            public string Name { get; set; } = "Warhammer Fantasy Battles 4ª edición";
            public int DefaultPointsLimit { get; set; } = 2000;

            public List<ArmyCategoryLimit> CategoryLimits { get; set; } = new();
        }

        public class ArmyCategoryLimit
        {
            public string CategoryId { get; set; } = string.Empty; // "Character", "Core", etc.
            public int? MinPercent { get; set; }
            public int? MaxPercent { get; set; }
        }

        public class ArmyCatalogue
        {
            public string Id { get; set; } = string.Empty;    // "undead_whfb4"
            public string Name { get; set; } = string.Empty;  // "No Muertos"
            public string EditionId { get; set; } = "WHFB4";

            public List<ArmyCategoryLimit> CategoryLimits { get; set; } = new();
            public List<string> AllowedMagicItemGroupIds { get; set; } = new();
            public List<UnitDefinition> Units { get; set; } = new();
        }

        public class UnitDefinition
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public UnitCategory Category { get; set; }

            public int BaseCost { get; set; }
            public int CostPerModel { get; set; }
            public int MinModels { get; set; }
            public int MaxModels { get; set; }

            public List<string> Tags { get; set; } = new();
            public string? Notes { get; set; }

            public List<OptionGroupDefinition> OptionGroups { get; set; } = new();
            public List<UnitConstraint> Constraints { get; set; } = new();
        }

        public class OptionGroupDefinition
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;

            public OptionSelectionMode SelectionMode { get; set; } = OptionSelectionMode.Multiple;
            public int? MaxSelections { get; set; }

            public List<OptionDefinition> Options { get; set; } = new();
        }

        public class OptionDefinition
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;

            public OptionType Type { get; set; } = OptionType.GenericUpgrade;
            public int Cost { get; set; }
            public bool PerModel { get; set; }

            public List<string> RequiredTags { get; set; } = new();
            public List<string> ForbiddenTags { get; set; } = new();

            public int? MagicItemPointsLimit { get; set; }
        }

        public class UnitConstraint
        {
            public UnitConstraintType Type { get; set; }
            public int Value { get; set; } = 1;
        }
    }
}
