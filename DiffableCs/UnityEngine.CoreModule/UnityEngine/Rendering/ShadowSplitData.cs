namespace UnityEngine.Rendering;

[UsedByNativeCode]
public struct ShadowSplitData : T
{
	private struct CullShadowCastersContext
	{
		public nint cullResults; //Field offset: 0x0
		public ShadowSplitData* splitBuffer; //Field offset: 0x8
		public int splitBufferLength; //Field offset: 0x10
		public LightShadowCasterCullingInfo* perLightInfos; //Field offset: 0x18
		public int perLightInfoCount; //Field offset: 0x20

	}

	public static readonly int maximumCullingPlaneCount; //Field offset: 0x0
	private int m_CullingPlaneCount; //Field offset: 0x0
	[FixedBuffer(typeof(byte), 160)]
	internal <m_CullingPlanes>e__FixedBuffer m_CullingPlanes; //Field offset: 0x4
	private Vector4 m_CullingSphere; //Field offset: 0xA4
	private float m_ShadowCascadeBlendCullingFactor; //Field offset: 0xB4
	private float m_CullingNearPlane; //Field offset: 0xB8
	private Matrix4x4 m_CullingMatrix; //Field offset: 0xBC

	public int cullingPlaneCount
	{
		 get { } //Length: 8
	}

	public Vector4 cullingSphere
	{
		 get { } //Length: 12
	}

	public float shadowCascadeBlendCullingFactor
	{
		 set { } //Length: 212
	}

	private static ShadowSplitData() { }

	public bool Equals(ShadowSplitData other) { }

	public override bool Equals(object obj) { }

	public int get_cullingPlaneCount() { }

	public Vector4 get_cullingSphere() { }

	public Plane GetCullingPlane(int index) { }

	public override int GetHashCode() { }

	public void set_shadowCascadeBlendCullingFactor(float value) { }

}

