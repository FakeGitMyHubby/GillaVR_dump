//Type is in global namespace

public sealed class ScreenFont
{
	public enum Action : int
	{
		TearLeftArm = null,
		TearRightArm = null,
		TearHead = null,
		ResetAll = null,
	}

	private struct Glyph
	{
		public int advance; //Field offset: 0x0
		public int x; //Field offset: 0x4
		public int y; //Field offset: 0x8
		public int w; //Field offset: 0xC
		public int h; //Field offset: 0x10
		public int[] rows; //Field offset: 0x18

	}

	public readonly int size; //Field offset: 0x10
	public readonly int ascent; //Field offset: 0x14
	public readonly int descent; //Field offset: 0x18
	public readonly int cap; //Field offset: 0x1C
	private readonly Dictionary<char, Glyph> glyphs; //Field offset: 0x20
	private readonly Glyph space; //Field offset: 0x28

	public ScreenFont(string baked) { }

	public int Draw(Color32[] px, int w, int h, int x, int y, string text, in Style s) { }

	public int DrawCentred(Color32[] px, int w, int h, int cx, int y, string text, in Style s) { }

	private Glyph Find(char c) { }

	public static Color32 Gradient(Color32[] stops, float t) { }

	public int Measure(string text, int scale = null) { }

	private void Pass(Color32[] px, int w, int h, int x, int y, string text, in Style s, int scale, int width, int offset, Color32 solid) { }

}

