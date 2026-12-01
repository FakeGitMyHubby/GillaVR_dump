namespace Fusion;

public class TickRateDivisorAttribute : PropertyAttribute
{
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18
	private readonly string <ObsoleteIndexName>k__BackingField; //Field offset: 0x20
	private readonly bool <ForceOne>k__BackingField; //Field offset: 0x28

	public bool ForceOne
	{
		 get { } //Length: 8
	}

	public string ObsoleteIndexName
	{
		 get { } //Length: 8
	}

	public string PropertyName
	{
		 get { } //Length: 8
	}

	public TickRateDivisorAttribute(string propertyName, string obsoleteIndexName, bool forceOne = null) { }

	public bool get_ForceOne() { }

	public string get_ObsoleteIndexName() { }

	public string get_PropertyName() { }

}

