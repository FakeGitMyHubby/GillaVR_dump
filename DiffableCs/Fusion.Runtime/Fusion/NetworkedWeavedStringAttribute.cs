namespace Fusion;

public class NetworkedWeavedStringAttribute : Attribute
{
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	private readonly string <CacheFieldName>k__BackingField; //Field offset: 0x18

	public string CacheFieldName
	{
		 get { } //Length: 8
	}

	public int Capacity
	{
		 get { } //Length: 8
	}

	public NetworkedWeavedStringAttribute(int capacity, string cacheFieldName) { }

	public string get_CacheFieldName() { }

	public int get_Capacity() { }

}

