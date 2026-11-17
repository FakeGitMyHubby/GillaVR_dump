namespace UnityEngine.UIElements.UIR;

internal struct BitmapAllocator32
{
	private struct BlitInfo
	{
		public Texture src; //Field offset: 0x0
		public RectInt srcRect; //Field offset: 0x8
		public Vector2Int dstPos; //Field offset: 0x18
		public int border; //Field offset: 0x20
		public Color tint; //Field offset: 0x24

	}

	private int m_PageHeight; //Field offset: 0x0
	private List<Page> m_Pages; //Field offset: 0x8
	private List<uint> m_AllocMap; //Field offset: 0x10
	private int m_EntryWidth; //Field offset: 0x18
	private int m_EntryHeight; //Field offset: 0x1C

	public int entryHeight
	{
		 get { } //Length: 8
	}

	public int entryWidth
	{
		 get { } //Length: 8
	}

	public BMPAlloc Allocate(BaseShaderInfoStorage storage) { }

	public void Construct(int pageHeight, int entryWidth = null, int entryHeight = null) { }

	private static byte CountTrailingZeroes(uint val) { }

	public void ForceFirstAlloc(ushort firstPageX, ushort firstPageY) { }

	public void Free(BMPAlloc alloc) { }

	public int get_entryHeight() { }

	public int get_entryWidth() { }

	internal void GetAllocPageAtlasLocation(int page, out ushort x, out ushort y) { }

}

