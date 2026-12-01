namespace Fusion;

public sealed class NetworkInputWeavedAttribute : Attribute
{
	private readonly int <WordCount>k__BackingField; //Field offset: 0x10
	private readonly uint <Key>k__BackingField; //Field offset: 0x14

	public uint Key
	{
		 get { } //Length: 8
	}

	public int WordCount
	{
		 get { } //Length: 8
	}

	public NetworkInputWeavedAttribute(uint key, int wordCount) { }

	public uint get_Key() { }

	public int get_WordCount() { }

}

