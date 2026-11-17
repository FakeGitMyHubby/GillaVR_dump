namespace UnityEngine.UIElements.UIR;

internal class TextureBlitter : T
{
	private struct ThreadData
	{
		public List<nint> allocations; //Field offset: 0x0

	}

	private static readonly int[] k_TextureIds; //Field offset: 0x0
	private static ProfilerMarker s_CommitSampler; //Field offset: 0x8
	private BlitInfo[] m_SingleBlit; //Field offset: 0x10
	private Material m_BlitMaterial; //Field offset: 0x18
	private MaterialPropertyBlock m_Properties; //Field offset: 0x20
	private RectInt m_Viewport; //Field offset: 0x28
	private RenderTexture m_PrevRT; //Field offset: 0x38
	private List<BlitInfo> m_PendingBlits; //Field offset: 0x40
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x48

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static TextureBlitter() { }

	public TextureBlitter(int capacity = null) { }

	private void BeginBlit(RenderTexture dst) { }

	public void BlitOneNow(RenderTexture dst, Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint) { }

	public void Commit(RenderTexture dst) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	private void DoBlit(IList<BlitInfo> blitInfos, int startIndex) { }

	private void EndBlit() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public void QueueBlit(Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

