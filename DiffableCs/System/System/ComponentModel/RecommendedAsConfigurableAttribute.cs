namespace System.ComponentModel;

public class RecommendedAsConfigurableAttribute : Attribute
{
	public static readonly RecommendedAsConfigurableAttribute No; //Field offset: 0x0
	public static readonly RecommendedAsConfigurableAttribute Yes; //Field offset: 0x8
	public static readonly RecommendedAsConfigurableAttribute Default; //Field offset: 0x10
	private readonly bool <RecommendedAsConfigurable>k__BackingField; //Field offset: 0x10

	public bool RecommendedAsConfigurable
	{
		 get { } //Length: 8
	}

	private static RecommendedAsConfigurableAttribute() { }

	public RecommendedAsConfigurableAttribute(bool recommendedAsConfigurable) { }

	public override bool Equals(object obj) { }

	public bool get_RecommendedAsConfigurable() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

