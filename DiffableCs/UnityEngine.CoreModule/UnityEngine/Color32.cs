namespace UnityEngine;

[DefaultMember("Item")]
[UsedByNativeCode]
public struct Color32 : Action<string, bool, DebugScreenCapture>, T
{
	[Ignore(DoesNotContributeToSize = True)]
	private int rgba; //Field offset: 0x0
	public byte r; //Field offset: 0x0
	public byte g; //Field offset: 0x1
	public byte b; //Field offset: 0x2
	public byte a; //Field offset: 0x3

	public Color32(byte r, byte g, byte b, byte a) { }

	[IsReadOnly]
	public override bool Equals(object other) { }

	[IsReadOnly]
	public bool Equals(Color32 other) { }

	[IsReadOnly]
	public bool Equals(in Color32 other) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static Color32 Lerp(Color32 a, Color32 b, float t) { }

	public static Color32 op_Implicit(Color c) { }

	public static Color op_Implicit(Color32 c) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

