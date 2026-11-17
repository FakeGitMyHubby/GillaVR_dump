namespace UnityEngine.Rendering;

public struct FilteringSettings : AlignOfHelper<UnsafeList<InternalMeshRendererSettings>>
{
	private RenderQueueRange m_RenderQueueRange; //Field offset: 0x0
	private int m_LayerMask; //Field offset: 0x8
	private uint m_RenderingLayerMask; //Field offset: 0xC
	private uint m_BatchLayerMask; //Field offset: 0x10
	private int m_ExcludeMotionVectorObjects; //Field offset: 0x14
	private int m_ForceAllMotionVectorObjects; //Field offset: 0x18
	private SortingLayerRange m_SortingLayerRange; //Field offset: 0x1C

	public uint batchLayerMask
	{
		 set { } //Length: 8
	}

	public bool excludeMotionVectorObjects
	{
		 set { } //Length: 12
	}

	public bool forceAllMotionVectorObjects
	{
		 set { } //Length: 12
	}

	public RenderQueueRange renderQueueRange
	{
		 get { } //Length: 8
	}

	public FilteringSettings(Nullable<RenderQueueRange> renderQueueRange = null, int layerMask = null, uint renderingLayerMask = null, int excludeMotionVectorObjects = null) { }

	public bool Equals(FilteringSettings other) { }

	public override bool Equals(object obj) { }

	public RenderQueueRange get_renderQueueRange() { }

	public override int GetHashCode() { }

	public static bool op_Equality(FilteringSettings left, FilteringSettings right) { }

	public void set_batchLayerMask(uint value) { }

	public void set_excludeMotionVectorObjects(bool value) { }

	public void set_forceAllMotionVectorObjects(bool value) { }

}

