namespace CampaignCompanion.Core.Catalog.Equipment;

/// <summary>
/// Defines a type of item in the Compendium, like Weapon or Tool
/// </summary>
/*
public sealed class ItemTypeDefinition : CatalogEntry
{
    public new const string SectionName = "Types";
}
*/

/// <summary>
/// Defines an item Rarity, like Common or Legendary
/// </summary>
public sealed class ItemRarityDefinition : CatalogEntry
{
    public new const string SectionName = "Rarities";
}

/// <summary>
/// A basic definition of an Item managed via the Compendium
/// </summary>
public class ItemDefinition : CatalogEntry
{
    public new const string SectionName = "Items";

    public float Value { get; set; }
    public int Weight { get; set; }
    //public string Type { get; set; } = string.Empty;

    public override bool Validate(out string errorMessage)
    {
        errorMessage = string.Empty;
        /*if (!Dependencies.ContainsKey(Type))
        {
            errorMessage = $"Invalid Type: '{Type}' is not listed as a dependency.";
            return false;
        }
        */
        if (Value < 0)
        {
            errorMessage = $"Invalid Value: '{Value}' is negative.";
            return false;
        }
        if (Weight < 0)
        {
            errorMessage = $"Invalid Weight: '{Weight}' is negative.";
            return false;
        }
        return true;
    }
}
