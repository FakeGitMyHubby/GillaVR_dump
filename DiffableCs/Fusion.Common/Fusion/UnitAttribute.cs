namespace Fusion;

[AttributeUsage(256)]
public sealed class UnitAttribute : DecoratingPropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly Units <Unit>k__BackingField; //Field offset: 0x18

	public Units Unit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UnitAttribute(Units units) { }

	[CompilerGenerated]
	public Units get_Unit() { }

}

