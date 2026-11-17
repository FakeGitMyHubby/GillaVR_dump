namespace UnityEngine.UIElements;

internal class DynamicAtlas : AtlasBase
{
	private Dictionary<Texture, TextureInfo> m_Database; //Field offset: 0x18
	private DynamicAtlasPage m_PointPage; //Field offset: 0x20
	private DynamicAtlasPage m_BilinearPage; //Field offset: 0x28
	private ColorSpace m_ColorSpace; //Field offset: 0x30
	private List<IPanel> m_Panels; //Field offset: 0x38
	private int m_MinAtlasSize; //Field offset: 0x40
	private int m_MaxAtlasSize; //Field offset: 0x44
	private int m_MaxSubTextureSize; //Field offset: 0x48
	private DynamicAtlasFilters m_ActiveFilters; //Field offset: 0x4C
	private DynamicAtlasCustomFilter m_CustomFilter; //Field offset: 0x50

	public DynamicAtlasFilters activeFilters
	{
		 set { } //Length: 36
	}

	public DynamicAtlasCustomFilter customFilter
	{
		 set { } //Length: 88
	}

	public static DynamicAtlasFilters defaultFilters
	{
		 get { } //Length: 8
	}

	internal bool isInitialized
	{
		 get { } //Length: 32
	}

	public int maxAtlasSize
	{
		 set { } //Length: 36
	}

	public int maxSubTextureSize
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public int minAtlasSize
	{
		 set { } //Length: 36
	}

	public DynamicAtlas() { }

	private void DestroyPages() { }

	public static DynamicAtlasFilters get_defaultFilters() { }

	internal bool get_isInitialized() { }

	public int get_maxSubTextureSize() { }

	private void InitPages() { }

	internal static bool IsTextureFormatSupported(TextureFormat format) { }

	public virtual bool IsTextureValid(Texture2D texture, FilterMode atlasFilterMode) { }

	protected override void OnAssignedToPanel(IPanel panel) { }

	protected override void OnRemovedFromPanel(IPanel panel) { }

	protected override void OnUpdateDynamicTextures(IPanel panel) { }

	public override void Reset() { }

	public override void ReturnAtlas(VisualElement ve, Texture2D src, TextureId atlas) { }

	public void set_activeFilters(DynamicAtlasFilters value) { }

	public void set_customFilter(DynamicAtlasCustomFilter value) { }

	public void set_maxAtlasSize(int value) { }

	public void set_maxSubTextureSize(int value) { }

	public void set_minAtlasSize(int value) { }

	public override bool TryGetAtlas(VisualElement ve, Texture2D src, out TextureId atlas, out RectInt atlasRect) { }

}

