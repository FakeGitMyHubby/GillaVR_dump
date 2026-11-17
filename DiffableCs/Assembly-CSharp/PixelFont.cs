//Type is in global namespace

public static class PixelFont
{
	public const int W = null; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const string AtlasChars = null; //Field offset: 0x0
	public const int AtlasCell = null; //Field offset: 0x0
	public const int AtlasCols = null; //Field offset: 0x0
	private static readonly Dictionary<char, byte[]> glyphs; //Field offset: 0x0

	private static PixelFont() { }

	public static Color32[] AtlasPixels(out int w, out int h) { }

	public static Rect AtlasRect(char c, int atlasW, int atlasH) { }

	public static void Draw(Color32[] px, int w, int h, int x, int y, string text, Color32 top, Color32 bottom) { }

	public static void Draw(Color32[] px, int w, int h, int x, int y, string text, Color32 colour, int scale = null) { }

	public static void Fill(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 colour) { }

	public static bool Lit(char c, int x, int y) { }

	public static int Measure(string text, int scale = null) { }

}

