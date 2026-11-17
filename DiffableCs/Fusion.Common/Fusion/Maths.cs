namespace Fusion;

public static class Maths
{
	private struct FastAbs2
	{
		public uint uint32; //Field offset: 0x0
		public float single; //Field offset: 0x0

	}

	private static class MemoryTracking
	{
		public static FusionUnsafeTrackingMode Mode; //Field offset: 0x0
		[NativeInteger]
		public static ConcurrentDictionary<nint, FusionUnsafeAllocInfo> Entries; //Field offset: 0x8

	}

	private const float ENRANGE = null; //Field offset: 0x0
	private const float UNRANGE = null; //Field offset: 0x0
	private const uint HALF_ENCODED = null; //Field offset: 0x0
	private const float ENCODER = null; //Field offset: 0x0
	private const float DECODER = null; //Field offset: 0x0
	private const uint MASK10BITS = null; //Field offset: 0x0
	private static byte[] _debruijnTable32; //Field offset: 0x0
	private static readonly int[] DeBruijnLookupLong; //Field offset: 0x8

	private static byte[] _debruijnTable32Trailing
	{
		 get { } //Length: 104
	}

	private static Maths() { }

	internal static int BitScan(uint value) { }

	public static int BitScanReverse(ulong v) { }

	public static int BitScanReverse(long v) { }

	public static int BitScanReverse(uint v) { }

	public static int BitScanReverse(int v) { }

	public static int BitsRequiredForNumber(uint n) { }

	public static int BitsRequiredForNumber(int n) { }

	public static short BytesRequiredForBits(short b) { }

	public static int BytesRequiredForBits(int b) { }

	public static int CeilToInt(double value) { }

	public static float Clamp(float v, float min, float max) { }

	public static double Clamp(double v, double min, double max) { }

	public static uint Clamp(uint v, uint min, uint max) { }

	public static int Clamp(int v, int min, int max) { }

	public static double Clamp01(double v) { }

	public static float Clamp01(float v) { }

	public static byte ClampToByte(int v) { }

	public static double CosineInterpolate(double a, double b, double t) { }

	public static int CountSetBits(ulong x) { }

	public static int CountUsedBitsMinOne(uint value) { }

	internal static int FloatAsInt(float f) { }

	public static int FloorToInt(double value) { }

	private static byte[] get__debruijnTable32Trailing() { }

	public static int IntsRequiredForBits(int b) { }

	public static double Lerp(double a, double b, double t) { }

	public static float Lerp(float a, float b, float t) { }

	public static double MicrosecondsToSeconds(long microseconds) { }

	public static long MillisecondsToMicroseconds(long milliseconds) { }

	public static double MillisecondsToSeconds(double seconds) { }

	public static uint Min(uint v, uint max) { }

	public static uint NextPowerOfTwo(uint v) { }

	public static string PrintBits(byte* data, int count) { }

	public static uint QuaternionCompress(Quaternion rot) { }

	public static Quaternion QuaternionDecompress(uint buffer) { }

	public static int RoundsEvenlyToBytesOrThrow(int bits) { }

	internal static ulong SafeShiftLeft(ulong value, int shift) { }

	internal static ulong SafeShiftLeft(ulong value, uint shift) { }

	public static long SecondsToMicroseconds(double seconds) { }

	public static long SecondsToMilliseconds(double seconds) { }

	public static int SizeOfBits() { }

	public static long ZigZagDecode(long i) { }

	public static int ZigZagDecode(int i) { }

	public static long ZigZagEncode(long i) { }

	public static int ZigZagEncode(int i) { }

}

