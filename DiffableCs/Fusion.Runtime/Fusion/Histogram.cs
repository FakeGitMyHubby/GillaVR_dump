namespace Fusion;

internal class Histogram
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Data>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	public enum QuantileEstimator : int
	{
		HyndmanFanType1 = null,
		HyndmanFanType2 = null,
		HyndmanFanType3 = null,
		HyndmanFanType4 = null,
		HyndmanFanType5 = null,
		HyndmanFanType6 = null,
		HyndmanFanType7 = null,
		HyndmanFanType8 = null,
		HyndmanFanType9 = null,
	}

	internal const int MaxResolution = null; //Field offset: 0x0
	internal const int MaxCapacity = null; //Field offset: 0x0
	private int resolution; //Field offset: 0x10
	private int minExp; //Field offset: 0x14
	private int maxExp; //Field offset: 0x18
	private double count; //Field offset: 0x20
	private double zeroCount; //Field offset: 0x28
	private readonly RingBuffer<double> bins; //Field offset: 0x30

	public double Count
	{
		 get { } //Length: 8
	}

	public Histogram() { }

	public Histogram(double min, double max, double error) { }

	public Histogram(double contrast, int resolution) { }

	public Histogram(int capacity) { }

	[CompilerGenerated]
	internal static double <QuantileWithEstimator>g__Upsample|26_0(double cutCount, ref <>c__DisplayClass26_0 unnamed_param_1) { }

	public double Base() { }

	private static double Base(int resolution) { }

	private int BinExponent(int index) { }

	public int BinIndex(int exponent) { }

	private double BinLowerBound(int index) { }

	private double BinMidpoint(int index) { }

	private static int Capacity(double contrast, int resolution) { }

	public void Clear() { }

	private static double Contrast(double min, double max) { }

	private static double CopySign(double x, double s) { }

	private int Downsample(int desiredMinExp, int desiredMaxExp) { }

	private int Exponent(double value) { }

	private static int Exponent(int resolution, double value) { }

	private static ValueTuple<double, int> FrExp(double value) { }

	public double get_Count() { }

	private static double LowerBound(int resolution, int exp) { }

	private static double MaxRelativeQuantileError(int resolution) { }

	public double MaxRelativeQuantileError() { }

	private static double MaxRelativeSampleError(int resolution) { }

	public double MaxRelativeSampleError() { }

	public double Mean() { }

	public double MeanGeometric() { }

	public double MeanHarmonic() { }

	public void Normalize() { }

	public void Print() { }

	public double Quantile(double fraction) { }

	public double QuantileWithEstimator(double fraction, QuantileEstimator estimator) { }

	public void Record(double value, double count) { }

	public void Record(double value) { }

	public void Rescale(double scaleFactor) { }

	private static int Resolution(double error) { }

	public double Variance() { }

}

