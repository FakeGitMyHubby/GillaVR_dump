namespace Fusion;

public class TickRateDivisorAttribute : PropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly string <ObsoleteIndexName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly bool <ForceOne>k__BackingField; //Field offset: 0x28

	public bool ForceOne
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ObsoleteIndexName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TickRateDivisorAttribute(string propertyName, string obsoleteIndexName, bool forceOne = null) { }

	[CompilerGenerated]
	public bool get_ForceOne() { }

	[CompilerGenerated]
	public string get_ObsoleteIndexName() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

}

