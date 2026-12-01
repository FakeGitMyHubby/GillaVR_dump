namespace UnityEngine.Rendering;

public struct RenderTargetIdentifier : KdTreeNode<TKey, TValue>
{
	public static readonly RenderTargetIdentifier Invalid; //Field offset: 0x0
	private BuiltinRenderTextureType m_Type; //Field offset: 0x0
	private int m_NameID; //Field offset: 0x4
	private EntityId m_EntityId; //Field offset: 0x8
	private nint m_BufferPointer; //Field offset: 0x10
	private int m_MipLevel; //Field offset: 0x18
	private CubemapFace m_CubeFace; //Field offset: 0x1C
	private int m_DepthSlice; //Field offset: 0x20

	public RenderTargetIdentifier(BuiltinRenderTextureType type) { }

	public RenderTargetIdentifier(int nameID) { }

	public RenderTargetIdentifier(int nameID, int mipLevel = null, CubemapFace cubeFace = null, int depthSlice = null) { }

	public RenderTargetIdentifier(RenderTargetIdentifier renderTargetIdentifier, int mipLevel, CubemapFace cubeFace = null, int depthSlice = null) { }

	public RenderTargetIdentifier(Texture tex) { }

	public bool Equals(RenderTargetIdentifier rhs) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(RenderTargetIdentifier lhs, RenderTargetIdentifier rhs) { }

	public static RenderTargetIdentifier op_Implicit(BuiltinRenderTextureType type) { }

	public static RenderTargetIdentifier op_Implicit(int nameID) { }

	public static RenderTargetIdentifier op_Implicit(Texture tex) { }

	public static bool op_Inequality(RenderTargetIdentifier lhs, RenderTargetIdentifier rhs) { }

	public override string ToString() { }

}

