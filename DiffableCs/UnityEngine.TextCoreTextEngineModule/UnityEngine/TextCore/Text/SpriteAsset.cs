namespace UnityEngine.TextCore.Text;

public class SpriteAsset : TextAsset
{
	private sealed class <>c__DisplayClass232_0
	{
		public HashSet<uint> successfullyAddedGlyphIndices; //Field offset: 0x10

		public <>c__DisplayClass232_0() { }

		internal bool <TryAddGlyphs>b__1(uint id) { }

	}

	internal Dictionary<int, int> m_NameLookup; //Field offset: 0x40
	internal Dictionary<uint, int> m_GlyphIndexLookup; //Field offset: 0x48
	internal FaceInfo m_FaceInfo; //Field offset: 0x50
	internal Texture m_SpriteAtlasTexture; //Field offset: 0xB0
	private float <width>k__BackingField; //Field offset: 0xB8
	private float <height>k__BackingField; //Field offset: 0xBC
	private List<SpriteCharacter> m_SpriteCharacterTable; //Field offset: 0xC0
	internal Dictionary<uint, SpriteCharacter> m_SpriteCharacterLookup; //Field offset: 0xC8
	private List<SpriteGlyph> m_SpriteGlyphTable; //Field offset: 0xD0
	internal Dictionary<uint, SpriteGlyph> m_SpriteGlyphLookup; //Field offset: 0xD8
	public List<SpriteAsset> fallbackSpriteAssets; //Field offset: 0xE0
	internal bool m_IsSpriteAssetLookupTablesDirty; //Field offset: 0xE8

	public FaceInfo faceInfo
	{
		 get { } //Length: 16
		internal set { } //Length: 36
	}

	internal float height
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Dictionary<uint, SpriteCharacter> spriteCharacterLookupTable
	{
		 get { } //Length: 36
		internal set { } //Length: 8
	}

	public List<SpriteCharacter> spriteCharacterTable
	{
		 get { } //Length: 36
		internal set { } //Length: 8
	}

	public List<SpriteGlyph> spriteGlyphTable
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public Texture spriteSheet
	{
		 get { } //Length: 8
		internal set { } //Length: 100
	}

	internal float width
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public SpriteAsset() { }

	public FaceInfo get_faceInfo() { }

	internal float get_height() { }

	public Dictionary<uint, SpriteCharacter> get_spriteCharacterLookupTable() { }

	public List<SpriteCharacter> get_spriteCharacterTable() { }

	public List<SpriteGlyph> get_spriteGlyphTable() { }

	public Texture get_spriteSheet() { }

	internal float get_width() { }

	public int GetSpriteIndexFromHashcode(int hashCode) { }

	public int GetSpriteIndexFromName(string name) { }

	public int GetSpriteIndexFromUnicode(uint unicode) { }

	public static SpriteAsset SearchForSpriteByHashCode(SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex, TextSettings textSettings = null) { }

	private static SpriteAsset SearchForSpriteByHashCodeInternal(SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, HashSet<int> searchedSpriteAssets, out int spriteIndex) { }

	private static SpriteAsset SearchForSpriteByHashCodeInternal(List<SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, HashSet<int> searchedSpriteAssets, out int spriteIndex) { }

	public static SpriteAsset SearchForSpriteByUnicode(SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	private static SpriteAsset SearchForSpriteByUnicodeInternal(SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, HashSet<int> searchedSpriteAssets, out int spriteIndex) { }

	private static SpriteAsset SearchForSpriteByUnicodeInternal(List<SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, HashSet<int> searchedSpriteAssets, out int spriteIndex) { }

	internal void set_faceInfo(FaceInfo value) { }

	private void set_height(float value) { }

	internal void set_spriteCharacterLookupTable(Dictionary<uint, SpriteCharacter> value) { }

	internal void set_spriteCharacterTable(List<SpriteCharacter> value) { }

	internal void set_spriteGlyphTable(List<SpriteGlyph> value) { }

	internal void set_spriteSheet(Texture value) { }

	private void set_width(float value) { }

	internal void SortCharacterTable() { }

	internal void SortGlyphAndCharacterTables() { }

	public void SortGlyphTable() { }

	public void UpdateLookupTables() { }

}

