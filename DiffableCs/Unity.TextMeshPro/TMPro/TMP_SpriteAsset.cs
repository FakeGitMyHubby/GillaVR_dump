namespace TMPro;

[ExcludeFromPreset]
[TMPHelpURL("Sprites")]
public class TMP_SpriteAsset : TMP_Asset
{
	[CompilerGenerated]
	private sealed class <DoSpriteAnimationInternal>d__7 : Func<InputControl, InputEventPtr, float>, T, Func<InputControl, InputEventPtr, float>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TMP_SpriteAnimator <>4__this; //Field offset: 0x20
		public int start; //Field offset: 0x28
		public int end; //Field offset: 0x2C
		public TMP_SpriteAsset spriteAsset; //Field offset: 0x30
		public int currentCharacter; //Field offset: 0x38
		public int framerate; //Field offset: 0x3C
		private int <currentFrame>5__2; //Field offset: 0x40
		private TMP_CharacterInfo <charInfo>5__3; //Field offset: 0x48
		private int <materialIndex>5__4; //Field offset: 0x1C0
		private int <vertexIndex>5__5; //Field offset: 0x1C4
		private TMP_MeshInfo <meshInfo>5__6; //Field offset: 0x1C8
		private float <baseSpriteScale>5__7; //Field offset: 0x218
		private float <elapsedTime>5__8; //Field offset: 0x21C
		private float <targetTime>5__9; //Field offset: 0x220

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <DoSpriteAnimationInternal>d__7(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static HashSet<EntityId> k_searchedSpriteAssets; //Field offset: 0x0
	internal Dictionary<int, int> m_NameLookup; //Field offset: 0xA0
	internal Dictionary<uint, int> m_GlyphIndexLookup; //Field offset: 0xA8
	public Texture spriteSheet; //Field offset: 0xB0
	[SerializeField]
	private List<TMP_SpriteCharacter> m_SpriteCharacterTable; //Field offset: 0xB8
	internal Dictionary<uint, TMP_SpriteCharacter> m_SpriteCharacterLookup; //Field offset: 0xC0
	[FormerlySerializedAs("m_SpriteGlyphTable")]
	[SerializeField]
	private List<TMP_SpriteGlyph> m_GlyphTable; //Field offset: 0xC8
	internal Dictionary<uint, TMP_SpriteGlyph> m_SpriteGlyphLookup; //Field offset: 0xD0
	public List<TMP_Sprite> spriteInfoList; //Field offset: 0xD8
	[SerializeField]
	public List<TMP_SpriteAsset> fallbackSpriteAssets; //Field offset: 0xE0
	internal bool m_IsSpriteAssetLookupTablesDirty; //Field offset: 0xE8

	public Dictionary<uint, TMP_SpriteCharacter> spriteCharacterLookupTable
	{
		 get { } //Length: 36
		internal set { } //Length: 8
	}

	public List<TMP_SpriteCharacter> spriteCharacterTable
	{
		 get { } //Length: 36
		internal set { } //Length: 8
	}

	public List<TMP_SpriteGlyph> spriteGlyphTable
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TMP_SpriteAsset() { }

	private void Awake() { }

	public Dictionary<uint, TMP_SpriteCharacter> get_spriteCharacterLookupTable() { }

	public List<TMP_SpriteCharacter> get_spriteCharacterTable() { }

	public List<TMP_SpriteGlyph> get_spriteGlyphTable() { }

	private Material GetDefaultSpriteMaterial() { }

	public int GetSpriteIndexFromHashcode(int hashCode) { }

	public int GetSpriteIndexFromName(string name) { }

	public int GetSpriteIndexFromUnicode(uint unicode) { }

	public static TMP_SpriteAsset SearchForSpriteByHashCode(TMP_SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex) { }

	private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(List<TMP_SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, out int spriteIndex) { }

	private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(TMP_SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, out int spriteIndex) { }

	public static TMP_SpriteAsset SearchForSpriteByUnicode(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(List<TMP_SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	internal void set_spriteCharacterLookupTable(Dictionary<uint, TMP_SpriteCharacter> value) { }

	internal void set_spriteCharacterTable(List<TMP_SpriteCharacter> value) { }

	internal void set_spriteGlyphTable(List<TMP_SpriteGlyph> value) { }

	internal void SortCharacterTable() { }

	internal void SortGlyphAndCharacterTables() { }

	public void SortGlyphTable() { }

	public void UpdateLookupTables() { }

	private void UpgradeSpriteAsset() { }

}

