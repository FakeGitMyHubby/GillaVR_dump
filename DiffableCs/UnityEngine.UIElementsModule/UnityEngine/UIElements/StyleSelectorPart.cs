namespace UnityEngine.UIElements;

internal struct StyleSelectorPart
{
	private string m_Value; //Field offset: 0x0
	private StyleSelectorType m_Type; //Field offset: 0x8
	internal object tempData; //Field offset: 0x10

	public StyleSelectorType type
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public string value
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public static StyleSelectorPart CreateClass(string className) { }

	public static StyleSelectorPart CreateId(string Id) { }

	public static StyleSelectorPart CreatePredicate(object predicate) { }

	public StyleSelectorType get_type() { }

	public string get_value() { }

	internal void set_type(StyleSelectorType value) { }

	internal void set_value(string value) { }

	public override string ToString() { }

}

