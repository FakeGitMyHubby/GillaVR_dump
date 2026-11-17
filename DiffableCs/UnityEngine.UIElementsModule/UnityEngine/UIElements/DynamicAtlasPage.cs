namespace UnityEngine.UIElements;

internal class DynamicAtlasPage : T2
{
	private static int s_TextureCounter; //Field offset: 0x0
	[CompilerGenerated]
	private TextureId <textureId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RenderTexture <atlas>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RenderTextureFormat <format>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly FilterMode <filterMode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector2Int <minSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector2Int <maxSize>k__BackingField; //Field offset: 0x30
	private readonly int m_1Padding; //Field offset: 0x38
	private readonly int m_2Padding; //Field offset: 0x3C
	private Allocator2D m_Allocator; //Field offset: 0x40
	private TextureBlitter m_Blitter; //Field offset: 0x48
	private Vector2Int m_CurrentSize; //Field offset: 0x50
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x58

	public RenderTexture atlas
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FilterMode filterMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RenderTextureFormat format
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TextureId textureId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DynamicAtlasPage(RenderTextureFormat format, FilterMode filterMode, Vector2Int minSize, Vector2Int maxSize) { }

	public void Commit() { }

	private RenderTexture CreateAtlasTexture() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	[CompilerGenerated]
	public RenderTexture get_atlas() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	public FilterMode get_filterMode() { }

	[CompilerGenerated]
	public RenderTextureFormat get_format() { }

	[CompilerGenerated]
	public TextureId get_textureId() { }

	public void Remove(Alloc2D alloc) { }

	[CompilerGenerated]
	private void set_atlas(RenderTexture value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	private void set_textureId(TextureId value) { }

	public bool TryAdd(Texture2D image, out Alloc2D alloc, out RectInt rect) { }

	public void Update(Texture2D image, RectInt rect) { }

	private void UpdateAtlasTexture() { }

}

