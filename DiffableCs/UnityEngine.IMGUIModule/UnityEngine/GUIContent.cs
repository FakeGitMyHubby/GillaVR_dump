namespace UnityEngine;

public class GUIContent
{
	private static readonly GUIContent s_Text; //Field offset: 0x0
	private static readonly GUIContent s_Image; //Field offset: 0x8
	private static readonly GUIContent s_TextImage; //Field offset: 0x10
	internal static string k_ZeroWidthSpace; //Field offset: 0x18
	public static GUIContent none; //Field offset: 0x20
	private string m_Text; //Field offset: 0x10
	private Texture m_Image; //Field offset: 0x18
	private string m_Tooltip; //Field offset: 0x20
	private string m_TextWithWhitespace; //Field offset: 0x28
	private Action OnTextChanged; //Field offset: 0x30

	internal event Action OnTextChanged
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public Texture image
	{
		 set { } //Length: 8
	}

	public string text
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	internal string textWithWhitespace
	{
		 get { } //Length: 112
		 set { } //Length: 128
	}

	public string tooltip
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static GUIContent() { }

	public GUIContent(GUIContent src) { }

	public GUIContent(string text, Texture image, string tooltip) { }

	public GUIContent(string text, string tooltip) { }

	public GUIContent(string text) { }

	public GUIContent() { }

	internal void add_OnTextChanged(Action value) { }

	internal static void ClearStaticCache() { }

	public string get_text() { }

	internal string get_textWithWhitespace() { }

	public string get_tooltip() { }

	internal void remove_OnTextChanged(Action value) { }

	public void set_image(Texture value) { }

	public void set_text(string value) { }

	internal void set_textWithWhitespace(string value) { }

	public void set_tooltip(string value) { }

	internal void SetTextWithoutNotify(string value) { }

	internal static GUIContent Temp(string t) { }

	public override string ToString() { }

}

