namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[UsedByNativeCode]
public abstract class PropertyAttribute : Attribute
{
	[CompilerGenerated]
	private int <order>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <applyToCollection>k__BackingField; //Field offset: 0x14

	public int order
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected PropertyAttribute() { }

	protected PropertyAttribute(bool applyToCollection) { }

	[CompilerGenerated]
	public void set_order(int value) { }

}

