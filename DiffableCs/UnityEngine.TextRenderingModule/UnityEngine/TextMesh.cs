namespace UnityEngine;

[NativeClass("TextRenderingPrivate::TextMesh")]
[NativeHeader("Modules/TextRendering/Public/TextMesh.h")]
[RequireComponent(typeof(Transform), typeof(MeshRenderer))]
public sealed class TextMesh : Component
{

	public TextAlignment alignment
	{
		 set { } //Length: 128
	}

	public TextAnchor anchor
	{
		 set { } //Length: 128
	}

	public float characterSize
	{
		 set { } //Length: 136
	}

	public Color color
	{
		 set { } //Length: 144
	}

	public Font font
	{
		 set { } //Length: 180
	}

	public int fontSize
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public string text
	{
		 set { } //Length: 516
	}

	public TextMesh() { }

	public int get_fontSize() { }

	private static int get_fontSize_Injected(nint _unity_self) { }

	public void set_alignment(TextAlignment value) { }

	private static void set_alignment_Injected(nint _unity_self, TextAlignment value) { }

	public void set_anchor(TextAnchor value) { }

	private static void set_anchor_Injected(nint _unity_self, TextAnchor value) { }

	public void set_characterSize(float value) { }

	private static void set_characterSize_Injected(nint _unity_self, float value) { }

	public void set_color(Color value) { }

	private static void set_color_Injected(nint _unity_self, in Color value) { }

	public void set_font(Font value) { }

	private static void set_font_Injected(nint _unity_self, nint value) { }

	public void set_fontSize(int value) { }

	private static void set_fontSize_Injected(nint _unity_self, int value) { }

	public void set_text(string value) { }

	private static void set_text_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

}

