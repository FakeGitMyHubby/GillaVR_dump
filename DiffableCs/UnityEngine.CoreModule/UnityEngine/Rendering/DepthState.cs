namespace UnityEngine.Rendering;

public struct DepthState : AlignOfHelper<UnsafeList<InternalMeshLodRendererSettings>>
{
	private byte m_WriteEnabled; //Field offset: 0x0
	private sbyte m_CompareFunction; //Field offset: 0x1

	public static DepthState defaultValue
	{
		 get { } //Length: 36
	}

	public DepthState(bool writeEnabled = null, CompareFunction compareFunction = null) { }

	public bool Equals(DepthState other) { }

	public override bool Equals(object obj) { }

	public static DepthState get_defaultValue() { }

	public override int GetHashCode() { }

}

