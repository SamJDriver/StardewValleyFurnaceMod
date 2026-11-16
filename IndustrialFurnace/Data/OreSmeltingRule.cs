namespace FurnaceSmokeStack.Data;

public class OreSmeltingRule
{
    public string QualifiedItemId { get; set; } = default!;

    public int CoalRequiredToSmelt {  get; set; }

    public int ItemConversionFactor { get; set; }
}

