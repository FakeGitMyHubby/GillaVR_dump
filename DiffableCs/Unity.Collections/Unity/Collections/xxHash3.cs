namespace Unity.Collections;

[BurstCompile]
[GenerateTestsForBurstCompatibility]
[GenerateTestsForBurstCompatibility]
[GenerateTestsForBurstCompatibility]
public static class xxHash3
{
	[UnmanagedFunctionPointer(2)]
	internal delegate Hash128Long_00000ADA$PostfixBurstDelegate
	{

		public Hash128Long_00000ADA$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, out uint4 result, AsyncCallback unnamed_param_5, object unnamed_param_6) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(byte* input, byte* dest, long length, byte* secret, out uint4 result) { }

	}

	internal static class Hash64Long_00000AD3$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static ulong Invoke(byte* input, byte* dest, long length, byte* secret) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate Hash64Long_00000AD3$PostfixBurstDelegate
	{

		public Hash64Long_00000AD3$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual ulong EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual ulong Invoke(byte* input, byte* dest, long length, byte* secret) { }

	}

	[GenerateTestsForBurstCompatibility]
	public struct StreamingState
	{
		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public struct ParallelWriter
		{
			[NativeDisableUnsafePtrRestriction]
			internal UnsafeQueueData* m_Buffer; //Field offset: 0x0
			internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x0
			[NativeSetThreadIndex]
			internal int m_ThreadIndex; //Field offset: 0x0

			public void Enqueue(T value) { }

			public void Enqueue(T value, int threadIndexOverride) { }

		}

		private static readonly int SECRET_LIMIT; //Field offset: 0x0
		private static readonly int NB_STRIPES_PER_BLOCK; //Field offset: 0x4
		private static readonly int INTERNAL_BUFFER_SIZE; //Field offset: 0x8
		private static readonly int INTERNAL_BUFFER_STRIPES; //Field offset: 0xC
		private StreamingStateData State; //Field offset: 0x0

		private ulong* Acc
		{
			[DebuggerStepThrough]
			 get { } //Length: 4
		}

		private byte* Buffer
		{
			[DebuggerStepThrough]
			 get { } //Length: 8
		}

		private byte* SecretKey
		{
			[DebuggerStepThrough]
			 get { } //Length: 8
		}

		private static StreamingState() { }

		public StreamingState(bool isHash64, ulong seed = null) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckKeySize(int isHash64) { }

		private void ConsumeStripes(ulong* acc, ref int nbStripesSoFar, byte* input, long totalStripes, byte* secret, int isHash64) { }

		public uint4 DigestHash128() { }

		public uint2 DigestHash64() { }

		private void DigestLong(ulong* acc, byte* secret, int isHash64) { }

		[DebuggerStepThrough]
		private ulong* get_Acc() { }

		[DebuggerStepThrough]
		private byte* get_Buffer() { }

		[DebuggerStepThrough]
		private byte* get_SecretKey() { }

		public void Reset(bool isHash64, ulong seed = null) { }

		public void Update(void* input, int length) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void Update(in T input) { }

	}

	private struct StreamingStateData
	{
		public ulong Acc; //Field offset: 0x0
		public byte Buffer; //Field offset: 0x40
		public int IsHash64; //Field offset: 0x140
		public int BufferedSize; //Field offset: 0x144
		public int NbStripesSoFar; //Field offset: 0x148
		public long TotalLength; //Field offset: 0x150
		public ulong Seed; //Field offset: 0x158
		public byte SecretKey; //Field offset: 0x160
		public byte _PadEnd; //Field offset: 0x21C

	}

	private struct ulong2
	{
		public ulong x; //Field offset: 0x0
		public ulong y; //Field offset: 0x8

		public ulong2(ulong x, ulong y) { }

	}

	private const int STRIPE_LEN = null; //Field offset: 0x0
	private const int MIDSIZE_STARTOFFSET = null; //Field offset: 0x0
	private const int MIDSIZE_MAX = null; //Field offset: 0x0
	private const ulong PRIME64_5 = null; //Field offset: 0x0
	private const ulong PRIME64_4 = null; //Field offset: 0x0
	private const ulong PRIME64_3 = null; //Field offset: 0x0
	private const ulong PRIME64_2 = null; //Field offset: 0x0
	private const ulong PRIME64_1 = null; //Field offset: 0x0
	private const uint PRIME32_5 = null; //Field offset: 0x0
	private const int MIDSIZE_LASTOFFSET = null; //Field offset: 0x0
	private const uint PRIME32_3 = null; //Field offset: 0x0
	private const uint PRIME32_1 = null; //Field offset: 0x0
	private const int BLOCK_LEN = null; //Field offset: 0x0
	private const int NB_ROUNDS = null; //Field offset: 0x0
	private const int SECRET_LASTACC_START = null; //Field offset: 0x0
	private const int SECRET_KEY_MIN_SIZE = null; //Field offset: 0x0
	private const int SECRET_KEY_SIZE = null; //Field offset: 0x0
	private const int SECRET_CONSUME_RATE = null; //Field offset: 0x0
	private const int ACC_NB = null; //Field offset: 0x0
	private const uint PRIME32_2 = null; //Field offset: 0x0
	private const int SECRET_MERGEACCS_START = null; //Field offset: 0x0

	private static ulong Avalanche(ulong h64) { }

	private static ulong AvalancheH64(ulong h64) { }

	internal static void Avx2Accumulate(ulong* acc, byte* input, byte* dest, byte* secret, long nbStripes, int isHash64) { }

	internal static void Avx2Accumulate512(ulong* acc, byte* input, byte* dest, byte* secret) { }

	internal static void Avx2HashLongInternalLoop(ulong* acc, byte* input, byte* dest, long length, byte* secret, int isHash64) { }

	internal static void Avx2ScrambleAcc(ulong* acc, byte* secret) { }

	internal static void DefaultAccumulate(ulong* acc, byte* input, byte* dest, byte* secret, long nbStripes, int isHash64) { }

	internal static void DefaultAccumulate512(ulong* acc, byte* input, byte* dest, byte* secret, int isHash64) { }

	private static void DefaultHashLongInternalLoop(ulong* acc, byte* input, byte* dest, long length, byte* secret, int isHash64) { }

	internal static void DefaultScrambleAcc(ulong* acc, byte* secret) { }

	internal static void EncodeSecretKey(byte* dst, byte* secret, ulong seed) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static uint4 Hash128(in T input) { }

	public static uint4 Hash128(void* input, long length, ulong seed) { }

	public static uint4 Hash128(void* input, void* destination, long length) { }

	public static uint4 Hash128(void* input, long length) { }

	public static uint4 Hash128(void* input, void* destination, long length, ulong seed) { }

	internal static void Hash128Internal(byte* input, byte* dest, long length, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len0To16(byte* input, long length, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len129To240(byte* input, long length, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len17To128(byte* input, long length, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len1To3(byte* input, long length, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len4To8(byte* input, long len, byte* secret, ulong seed, out uint4 result) { }

	private static void Hash128Len9To16(byte* input, long len, byte* secret, ulong seed, out uint4 result) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(Hash128Long_00000ADA$PostfixBurstDelegate))]
	private static void Hash128Long(byte* input, byte* dest, long length, byte* secret, out uint4 result) { }

	[BurstCompile]
	internal static void Hash128Long$BurstManaged(byte* input, byte* dest, long length, byte* secret, out uint4 result) { }

	public static uint2 Hash64(void* input, long length) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static uint2 Hash64(in T input) { }

	public static uint2 Hash64(void* input, long length, ulong seed) { }

	internal static ulong Hash64Internal(byte* input, byte* dest, long length, byte* secret, ulong seed) { }

	private static ulong Hash64Len0To16(byte* input, long length, byte* secret, ulong seed) { }

	private static ulong Hash64Len129To240(byte* input, long length, byte* secret, ulong seed) { }

	private static ulong Hash64Len17To128(byte* input, long length, byte* secret, ulong seed) { }

	private static ulong Hash64Len1To3(byte* input, long len, byte* secret, ulong seed) { }

	private static ulong Hash64Len4To8(byte* input, long length, byte* secret, ulong seed) { }

	private static ulong Hash64Len9To16(byte* input, long length, byte* secret, ulong seed) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(Hash64Long_00000AD3$PostfixBurstDelegate))]
	private static ulong Hash64Long(byte* input, byte* dest, long length, byte* secret) { }

	[BurstCompile]
	internal static ulong Hash64Long$BurstManaged(byte* input, byte* dest, long length, byte* secret) { }

	internal static ulong MergeAcc(ulong* acc, byte* secret, ulong start) { }

	private static ulong Mix16(byte* input, byte* secret, ulong seed) { }

	private static ulong Mix2Acc(ulong acc0, ulong acc1, byte* secret) { }

	private static ulong2 Mix32(ulong2 acc, byte* input_1, byte* input_2, byte* secret, ulong seed) { }

	private static ulong Mul128Fold64(ulong lhs, ulong rhs) { }

	private static ulong Mul32To64(uint x, uint y) { }

	private static uint Read32LE(void* addr) { }

	private static ulong Read64LE(void* addr) { }

	private static uint RotL32(uint x, int r) { }

	private static ulong RotL64(ulong x, int r) { }

	private static ulong rrmxmx(ulong h64, ulong length) { }

	private static uint Swap32(uint x) { }

	private static ulong Swap64(ulong x) { }

	internal static uint2 ToUint2(ulong u) { }

	internal static uint4 ToUint4(ulong ul0, ulong ul1) { }

	private static void Write64LE(void* addr, ulong value) { }

	private static ulong XorShift64(ulong v64, int shift) { }

}

