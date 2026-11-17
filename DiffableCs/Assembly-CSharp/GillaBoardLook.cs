//Type is in global namespace

public static class GillaBoardLook
{
	public static readonly Color32[] White; //Field offset: 0x0
	public static readonly Color32[] Soft; //Field offset: 0x8
	public static readonly Color32[] Dim; //Field offset: 0x10
	public static readonly Color32 Band; //Field offset: 0x18
	public static readonly Color32 OtherBand; //Field offset: 0x1C
	public static readonly Color32 PickedBand; //Field offset: 0x20
	public static readonly Color32 Dots; //Field offset: 0x24
	public static readonly Color32 Edge; //Field offset: 0x28
	public static readonly Color32 Solid; //Field offset: 0x2C
	public static readonly Color32[] Gold; //Field offset: 0x30
	public static readonly Color32[] Red; //Field offset: 0x38
	private static readonly Color32 CoinLight; //Field offset: 0x40
	private static readonly Color32 CoinBody; //Field offset: 0x44
	private static readonly Color32 CoinDark; //Field offset: 0x48
	private static readonly Color32 CoinMark; //Field offset: 0x4C
	public static readonly Color32 GoldTag; //Field offset: 0x50
	public static readonly Color32 GoldTagPicked; //Field offset: 0x54
	private static Color32[] back; //Field offset: 0x58
	private static int backW; //Field offset: 0x60

	private static GillaBoardLook() { }

	public static void Box(Color32[] px, int w, int h, int x, int y, int bw, int bh, Color32 colour) { }

	private static Color32 C(byte r, byte g, byte b) { }

	public static void Clear(Color32[] px, int w, int h) { }

	public static void Coin(Color32[] px, int w, int h, int x, int y, int scale = null) { }

	public static void Frame(Color32[] px, int w, int h, int inset = null) { }

	private static Color32 G(byte v) { }

	public static void Rule(Color32[] px, int w, int h, int x0, int x1, int y) { }

}

