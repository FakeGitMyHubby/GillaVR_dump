namespace Fusion;

[AttributeUsage(64, AllowMultiple = False, Inherited = False)]
public sealed class NetworkSerializeMethodAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <MaxSize>k__BackingField; //Field offset: 0x10

	[Obsolete("No longer used. Use a method that returns a struct instead.", True)]
	public int MaxSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetworkSerializeMethodAttribute() { }

	[CompilerGenerated]
	public int get_MaxSize() { }

	[CompilerGenerated]
	public void set_MaxSize(int value) { }

}

