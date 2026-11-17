namespace Fusion;

internal class ExponentialDecay
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <Fraction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <Time>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <TimeScale>k__BackingField; //Field offset: 0x20

	public double Fraction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public double Rate
	{
		 get { } //Length: 112
	}

	public double Time
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public double TimeScale
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public ExponentialDecay(double fraction, double time) { }

	public double Calculate(double elapsed) { }

	public double CalculateLimit(double period) { }

	[CompilerGenerated]
	public double get_Fraction() { }

	public double get_Rate() { }

	[CompilerGenerated]
	public double get_Time() { }

	[CompilerGenerated]
	public double get_TimeScale() { }

	[CompilerGenerated]
	internal void set_Fraction(double value) { }

	[CompilerGenerated]
	internal void set_Time(double value) { }

	[CompilerGenerated]
	internal void set_TimeScale(double value) { }

}

