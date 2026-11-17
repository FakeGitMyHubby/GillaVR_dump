namespace UnityEngine.UIElements;

public struct StyleFontDefinition : T1, T
{
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[SerializeField]
	private FontDefinition m_Value; //Field offset: 0x8

	public StyleKeyword keyword
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FontDefinition value
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	internal StyleFontDefinition(FontAsset f, StyleKeyword keyword) { }

	public StyleFontDefinition(FontDefinition f) { }

	public StyleFontDefinition(FontAsset f) { }

	public StyleFontDefinition(Font f) { }

	public StyleFontDefinition(StyleKeyword keyword) { }

	internal StyleFontDefinition(FontDefinition f, StyleKeyword keyword) { }

	internal StyleFontDefinition(Font f, StyleKeyword keyword) { }

	public override bool Equals(object obj) { }

	public bool Equals(StyleFontDefinition other) { }

	public StyleKeyword get_keyword() { }

	public FontDefinition get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleFontDefinition left, StyleFontDefinition right) { }

	public static StyleFontDefinition op_Implicit(StyleKeyword keyword) { }

	public static StyleFontDefinition op_Implicit(FontDefinition f) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(FontDefinition value) { }

}

