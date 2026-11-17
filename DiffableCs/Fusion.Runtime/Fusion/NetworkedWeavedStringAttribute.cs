namespace Fusion;

[AttributeUsage(128)]
public class NetworkedWeavedStringAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly string <CacheFieldName>k__BackingField; //Field offset: 0x18

	public string CacheFieldName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkedWeavedStringAttribute(int capacity, string cacheFieldName) { }

	[CompilerGenerated]
	public string get_CacheFieldName() { }

	[CompilerGenerated]
	public int get_Capacity() { }

}

