namespace Fusion;

public sealed class NetworkedWeavedAttribute : Attribute
{
	private readonly int <WordOffset>k__BackingField; //Field offset: 0x10
	private readonly int <WordCount>k__BackingField; //Field offset: 0x14

	public int WordCount
	{
		 get { } //Length: 8
	}

	public int WordOffset
	{
		 get { } //Length: 8
	}

	public NetworkedWeavedAttribute(int wordOffset, int wordCount) { }

	public int get_WordCount() { }

	public int get_WordOffset() { }

}

