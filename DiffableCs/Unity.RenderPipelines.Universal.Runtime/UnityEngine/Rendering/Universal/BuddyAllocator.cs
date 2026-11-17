namespace UnityEngine.Rendering.Universal;

internal struct BuddyAllocator : T
{
	private class LightCookieShaderData : T
	{
		private int m_Size; //Field offset: 0x10
		private bool m_UseStructuredBuffer; //Field offset: 0x14
		private Matrix4x4[] m_WorldToLightCpuData; //Field offset: 0x18
		private Vector4[] m_AtlasUVRectCpuData; //Field offset: 0x20
		private float[] m_LightTypeCpuData; //Field offset: 0x28
		private ShaderBitArray m_CookieEnableBitsCpuData; //Field offset: 0x30
		private ComputeBuffer m_WorldToLightBuffer; //Field offset: 0x38
		private ComputeBuffer m_AtlasUVRectBuffer; //Field offset: 0x40
		private ComputeBuffer m_LightTypeBuffer; //Field offset: 0x48
		[CompilerGenerated]
		private bool <isUploaded>k__BackingField; //Field offset: 0x50

		public Vector4[] atlasUVRects
		{
			 get { } //Length: 8
		}

		public ShaderBitArray cookieEnableBits
		{
			 get { } //Length: 8
		}

		public bool isUploaded
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public float[] lightTypes
		{
			 get { } //Length: 8
		}

		public Matrix4x4[] worldToLights
		{
			 get { } //Length: 8
		}

		public LightCookieShaderData(int size, bool useStructuredBuffer) { }

		public void Clear(CommandBuffer cmd) { }

		public void Dispose() { }

		public Vector4[] get_atlasUVRects() { }

		public ShaderBitArray get_cookieEnableBits() { }

		[CompilerGenerated]
		public bool get_isUploaded() { }

		public float[] get_lightTypes() { }

		public Matrix4x4[] get_worldToLights() { }

		public void Resize(int size) { }

		[CompilerGenerated]
		public void set_isUploaded(bool value) { }

		public void Upload(CommandBuffer cmd) { }

	}

	private void* m_Data; //Field offset: 0x0
	private ValueTuple<int, int> m_ActiveFreeMaskCounts; //Field offset: 0x8
	private ValueTuple<int, int> m_FreeMasksStorage; //Field offset: 0x10
	private ValueTuple<int, int> m_FreeMaskIndicesStorage; //Field offset: 0x18
	private Allocator m_Allocator; //Field offset: 0x20

	private NativeArray<int> freeMaskCounts
	{
		 get { } //Length: 76
	}

	private NativeArray<int> freeMaskIndicesStorage
	{
		 get { } //Length: 76
	}

	private NativeArray<ulong> freeMasksStorage
	{
		 get { } //Length: 76
	}

	private Header header
	{
		 get { } //Length: 60
	}

	public int levelCount
	{
		 get { } //Length: 64
	}

	public BuddyAllocator(int levelCount, int branchingOrder, Allocator allocator = null) { }

	private static int AlignForward(int offset, int alignment) { }

	private static ValueTuple<int, int> AllocateRange(int length, ref int dataSize) { }

	public void Dispose() { }

	public void Free(BuddyAllocation allocation) { }

	private NativeArray<int> FreeMaskIndices(int level) { }

	private NativeArray<ulong> FreeMasks(int level) { }

	private NativeArray<int> get_freeMaskCounts() { }

	private NativeArray<int> get_freeMaskIndicesStorage() { }

	private NativeArray<ulong> get_freeMasksStorage() { }

	private Header get_header() { }

	public int get_levelCount() { }

	private NativeArray<T> GetNativeArray(int offset, int length) { }

	private static int LevelLength(int level, int branchingOrder) { }

	private static int LevelLength64(int level, int branchingOrder) { }

	private static int LevelOffset(int level, int branchingOrder) { }

	private static int LevelOffset64(int level, int branchingOrder) { }

	private static int Pow2(int n) { }

	private static int Pow2N(int x, int n) { }

	private static void* PtrAdd(void* ptr, int bytes) { }

	public bool TryAllocate(int requestedLevel, out BuddyAllocation allocation) { }

}

