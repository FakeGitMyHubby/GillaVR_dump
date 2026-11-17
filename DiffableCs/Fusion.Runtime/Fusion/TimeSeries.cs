namespace Fusion;

internal class TimeSeries
{
	public enum ValidateResult : int
	{
		Ok = null,
		Error = null,
		NotFound = null,
		InvalidTickRate = null,
		ServerIndexOutOfRange = null,
		ClientSendIndexOutOfRange = null,
		ServerSendIndexOutOfRange = null,
		ServerSendRateLargerThanTickRate = null,
	}

	private static readonly Comparison<double> DoubleComparison; //Field offset: 0x0
	private double _mean; //Field offset: 0x10
	private double _varSum; //Field offset: 0x18
	private readonly RingBuffer<double> _samples; //Field offset: 0x20
	private List<double> _list; //Field offset: 0x28

	public double Avg
	{
		 get { } //Length: 8
	}

	public int Capacity
	{
		 get { } //Length: 80
	}

	public int Count
	{
		 get { } //Length: 80
	}

	public double Dev
	{
		 get { } //Length: 128
	}

	public bool IsEmpty
	{
		 get { } //Length: 80
	}

	public bool IsFull
	{
		 get { } //Length: 80
	}

	public double Latest
	{
		 get { } //Length: 104
	}

	public double Max
	{
		 get { } //Length: 212
	}

	public double MeanAbsDev
	{
		 get { } //Length: 236
	}

	public double Median
	{
		 get { } //Length: 864
	}

	public double MedianAbsDev
	{
		 get { } //Length: 708
	}

	public double Min
	{
		 get { } //Length: 212
	}

	public double Var
	{
		 get { } //Length: 72
	}

	private static TimeSeries() { }

	public TimeSeries(int capacity) { }

	[CompilerGenerated]
	internal static double <InverseCdfNormal>g__Polynomial|35_0(double x) { }

	public void Add(double value) { }

	public void Clear() { }

	public void Fill(double value) { }

	internal static double FindMedian(List<double> list) { }

	public double get_Avg() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public double get_Dev() { }

	public bool get_IsEmpty() { }

	public bool get_IsFull() { }

	public double get_Latest() { }

	public double get_Max() { }

	public double get_MeanAbsDev() { }

	public double get_Median() { }

	public double get_MedianAbsDev() { }

	public double get_Min() { }

	public double get_Var() { }

	public static double InverseCdfNormal(double p) { }

	public double QuantileNormal(double p) { }

	public double Smoothed(double alpha) { }

}

