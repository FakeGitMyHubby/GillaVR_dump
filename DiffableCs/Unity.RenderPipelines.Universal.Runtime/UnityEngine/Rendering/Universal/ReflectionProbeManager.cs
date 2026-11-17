namespace UnityEngine.Rendering.Universal;

internal struct ReflectionProbeManager : AlignOfHelper<InternalMeshLodRendererSettings>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <levels>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	private struct CachedProbe
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <dataIndices>e__FixedBuffer
		{
			public int FixedElementField; //Field offset: 0x0

		}

		private static class ShaderConstants
		{
			public static readonly int _Grain_Texture; //Field offset: 0x0
			public static readonly int _Grain_Params; //Field offset: 0x4
			public static readonly int _Grain_TilingParams; //Field offset: 0x8
			public static readonly int _BlueNoise_Texture; //Field offset: 0xC
			public static readonly int _Dithering_Params; //Field offset: 0x10
			public static readonly int _Quad_View_Uv_Remap_scalesXR; //Field offset: 0x14
			public static readonly int _Quad_View_Uv_Remap_offsetsXR; //Field offset: 0x18
			public static readonly int _SourceSize; //Field offset: 0x1C

			private static ShaderConstants() { }

		}

		public uint updateCount; //Field offset: 0x0
		public Hash128 imageContentsHash; //Field offset: 0x8
		public int size; //Field offset: 0x18
		public int mipCount; //Field offset: 0x1C
		[FixedBuffer(typeof(int), 7)]
		public <dataIndices>e__FixedBuffer dataIndices; //Field offset: 0x20
		[FixedBuffer(typeof(int), 7)]
		public <levels>e__FixedBuffer levels; //Field offset: 0x3C
		public Texture texture; //Field offset: 0x58
		public int lastUsed; //Field offset: 0x60
		public Vector4 hdrData; //Field offset: 0x64
		public ReflectionProbe sourceProbe; //Field offset: 0x78

	}

	private const int k_MaxMipCount = null; //Field offset: 0x0
	private const string k_ReflectionProbeAtlasName = null; //Field offset: 0x0
	private int2 m_Resolution; //Field offset: 0x0
	private RenderTexture m_AtlasTexture0; //Field offset: 0x8
	private RenderTexture m_AtlasTexture1; //Field offset: 0x10
	private RTHandle m_AtlasTexture0Handle; //Field offset: 0x18
	private BuddyAllocator m_AtlasAllocator; //Field offset: 0x20
	private Dictionary<EntityId, CachedProbe> m_Cache; //Field offset: 0x48
	private Dictionary<EntityId, int> m_WarningCache; //Field offset: 0x50
	private List<EntityId> m_NeedsUpdate; //Field offset: 0x58
	private List<EntityId> m_NeedsRemove; //Field offset: 0x60
	private Vector4[] m_BoxMax; //Field offset: 0x68
	private Vector4[] m_BoxMin; //Field offset: 0x70
	private Vector4[] m_ProbePosition; //Field offset: 0x78
	private Vector4[] m_MipScaleOffset; //Field offset: 0x80
	private Vector4[] m_Rotations; //Field offset: 0x88

	public RenderTexture atlasRT
	{
		 get { } //Length: 8
	}

	public RTHandle atlasRTHandle
	{
		 get { } //Length: 8
	}

	public static ReflectionProbeManager Create() { }

	public void Dispose() { }

	public RenderTexture get_atlasRT() { }

	public RTHandle get_atlasRTHandle() { }

	private float4 GetScaleOffset(int level, int dataIndex, bool includePadding, bool yflip) { }

	private void Init() { }

	public void UpdateGpuData(CommandBuffer cmd, ref CullingResults cullResults) { }

}

