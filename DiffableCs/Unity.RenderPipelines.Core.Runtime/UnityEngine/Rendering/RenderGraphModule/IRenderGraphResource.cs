namespace UnityEngine.Rendering.RenderGraphModule;

internal class IRenderGraphResource
{
	public bool imported; //Field offset: 0x10
	public bool shared; //Field offset: 0x11
	public bool sharedExplicitRelease; //Field offset: 0x12
	public bool requestFallBack; //Field offset: 0x13
	public uint writeCount; //Field offset: 0x14
	public uint readCount; //Field offset: 0x18
	public int cachedHash; //Field offset: 0x1C
	public int transientPassIndex; //Field offset: 0x20
	public int sharedResourceLastFrameUsed; //Field offset: 0x24
	public bool isBackBuffer; //Field offset: 0x28

	public IRenderGraphResource() { }

	public virtual void CreateGraphicsResource() { }

	public virtual void CreatePooledGraphicsResource(int frameIndex, int executionCount) { }

	public virtual int GetDescHashCode() { }

	public virtual string GetName() { }

	public virtual int GetSortIndex() { }

	public virtual void IncrementReadCount() { }

	public virtual uint IncrementWriteCount() { }

	public virtual bool IsCreated() { }

	public virtual bool NeedsFallBack() { }

	public virtual void ReleaseGraphicsResource() { }

	public virtual void ReleasePooledGraphicsResource(int frameIndex, int executionCount) { }

	public virtual void Reset(IRenderGraphResourcePool _ = null) { }

	public virtual void UpdateGraphicsResource() { }

}

