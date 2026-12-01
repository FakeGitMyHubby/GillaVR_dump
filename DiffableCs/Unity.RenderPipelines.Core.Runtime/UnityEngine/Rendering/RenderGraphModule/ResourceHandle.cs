namespace UnityEngine.Rendering.RenderGraphModule;

internal struct ResourceHandle : IEquatable<VolumeParameter<TextureGradient>>
{
	private const uint kIndexMask = null; //Field offset: 0x0
	private const uint kVersionMask = null; //Field offset: 0x0
	private const int kVersionShift = null; //Field offset: 0x0
	private const uint kNotVersionedBit = null; //Field offset: 0x0
	private static uint s_CurrentValidBit; //Field offset: 0x0
	private readonly uint m_VersionIndex; //Field offset: 0x0
	private readonly uint m_Validity; //Field offset: 0x4
	private readonly RenderGraphResourceType m_Type; //Field offset: 0x8

	public int index
	{
		 get { } //Length: 8
	}

	public bool IsVersioned
	{
		 get { } //Length: 16
	}

	public int iType
	{
		 get { } //Length: 84
	}

	public RenderGraphResourceType type
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 20
	}

	private static ResourceHandle() { }

	internal ResourceHandle(int index, RenderGraphResourceType type, bool shared) { }

	internal ResourceHandle(in ResourceHandle h, int version) { }

	public bool Equals(ResourceHandle hdl) { }

	public override bool Equals(object obj) { }

	public int get_index() { }

	public bool get_IsVersioned() { }

	public int get_iType() { }

	public RenderGraphResourceType get_type() { }

	public int get_version() { }

	public override int GetHashCode() { }

	public bool IsNull() { }

	public bool IsValid() { }

	public static void NewFrame(int executionIndex) { }

	public static bool op_Equality(ResourceHandle lhs, ResourceHandle rhs) { }

	public static bool op_Inequality(ResourceHandle lhs, ResourceHandle rhs) { }

}

