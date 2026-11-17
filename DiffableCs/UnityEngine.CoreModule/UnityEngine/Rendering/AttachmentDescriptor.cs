namespace UnityEngine.Rendering;

public struct AttachmentDescriptor : AlignOfHelper<UnsafeList<short>>
{
	private RenderBufferLoadAction m_LoadAction; //Field offset: 0x0
	private RenderBufferStoreAction m_StoreAction; //Field offset: 0x4
	private GraphicsFormat m_Format; //Field offset: 0x8
	private RenderTargetIdentifier m_LoadStoreTarget; //Field offset: 0x10
	private RenderTargetIdentifier m_ResolveTarget; //Field offset: 0x38
	private Color m_ClearColor; //Field offset: 0x60
	private float m_ClearDepth; //Field offset: 0x70
	private uint m_ClearStencil; //Field offset: 0x74

	public Color clearColor
	{
		 set { } //Length: 12
	}

	public float clearDepth
	{
		 set { } //Length: 8
	}

	public uint clearStencil
	{
		 set { } //Length: 8
	}

	public RenderBufferLoadAction loadAction
	{
		 set { } //Length: 8
	}

	public RenderTargetIdentifier loadStoreTarget
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public RenderTargetIdentifier resolveTarget
	{
		 set { } //Length: 24
	}

	public RenderBufferStoreAction storeAction
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AttachmentDescriptor(GraphicsFormat format) { }

	public bool Equals(AttachmentDescriptor other) { }

	public override bool Equals(object obj) { }

	public RenderTargetIdentifier get_loadStoreTarget() { }

	public RenderBufferStoreAction get_storeAction() { }

	public override int GetHashCode() { }

	public void set_clearColor(Color value) { }

	public void set_clearDepth(float value) { }

	public void set_clearStencil(uint value) { }

	public void set_loadAction(RenderBufferLoadAction value) { }

	public void set_loadStoreTarget(RenderTargetIdentifier value) { }

	public void set_resolveTarget(RenderTargetIdentifier value) { }

	public void set_storeAction(RenderBufferStoreAction value) { }

}

