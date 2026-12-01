namespace Fusion;

public sealed class NetworkStructWeavedAttribute : Attribute
{
	private readonly int <WordCount>k__BackingField; //Field offset: 0x10
	private readonly bool <IsGenericComposite>k__BackingField; //Field offset: 0x14

	internal bool IsGenericComposite
	{
		 get { } //Length: 8
	}

	public int WordCount
	{
		 get { } //Length: 8
	}

	public NetworkStructWeavedAttribute(int wordCount) { }

	internal NetworkStructWeavedAttribute(int wordCount, bool isGenericComposite) { }

	internal bool get_IsGenericComposite() { }

	public int get_WordCount() { }

}

