namespace UnityEngine.Rendering;

public class BufferedRTHandleSystem : IEquatable<StructMultiKey<TSource, TSource>>
{
	private Dictionary<int, RTHandle[]> m_RTHandles; //Field offset: 0x10
	private RTHandleSystem m_RTHandleSystem; //Field offset: 0x18
	private bool m_DisposedValue; //Field offset: 0x20

	public int maxHeight
	{
		 get { } //Length: 24
	}

	public int maxWidth
	{
		 get { } //Length: 24
	}

	public RTHandleProperties rtHandleProperties
	{
		 get { } //Length: 36
	}

	public BufferedRTHandleSystem() { }

	public void AllocBuffer(int bufferId, Func<RTHandleSystem, int, RTHandle> allocator, int bufferCount) { }

	public void AllocBuffer(int bufferId, int bufferCount, ref RenderTextureDescriptor descriptor, FilterMode filterMode = null, TextureWrapMode wrapMode = null, bool isShadowMap = null, int anisoLevel = null, float mipMapBias = null, string name = null) { }

	public Vector2 CalculateRatioAgainstMaxSize(int width, int height) { }

	public void ClearBuffers(CommandBuffer cmd) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public int get_maxHeight() { }

	public int get_maxWidth() { }

	public RTHandleProperties get_rtHandleProperties() { }

	public RTHandle GetFrameRT(int bufferId, int frameIndex) { }

	public int GetNumFramesAllocated(int bufferId) { }

	public void ReleaseAll() { }

	public void ReleaseBuffer(int bufferId) { }

	public void ResetReferenceSize(int width, int height) { }

	private void Swap() { }

	public void SwapAndSetReferenceSize(int width, int height) { }

}

