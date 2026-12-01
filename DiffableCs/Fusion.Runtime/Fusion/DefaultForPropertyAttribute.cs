namespace Fusion;

public sealed class DefaultForPropertyAttribute : PropertyAttribute
{
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18
	private readonly int <WordOffset>k__BackingField; //Field offset: 0x20
	private readonly int <WordCount>k__BackingField; //Field offset: 0x24

	public string PropertyName
	{
		 get { } //Length: 8
	}

	public int WordCount
	{
		 get { } //Length: 8
	}

	public int WordOffset
	{
		 get { } //Length: 8
	}

	public DefaultForPropertyAttribute(string propertyName, int wordOffset, int wordCount) { }

	public string get_PropertyName() { }

	public int get_WordCount() { }

	public int get_WordOffset() { }

}

