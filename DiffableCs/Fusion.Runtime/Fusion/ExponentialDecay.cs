namespace Fusion;

internal class ExponentialDecay
{
	private double <Fraction>k__BackingField; //Field offset: 0x10
	private double <Time>k__BackingField; //Field offset: 0x18
	private double <TimeScale>k__BackingField; //Field offset: 0x20

	public double Fraction
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public double Rate
	{
		 get { } //Length: 112
	}

	public double Time
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public double TimeScale
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public ExponentialDecay(double fraction, double time) { }

	public double Calculate(double elapsed) { }

	public double CalculateLimit(double period) { }

	public double get_Fraction() { }

	public double get_Rate() { }

	public double get_Time() { }

	public double get_TimeScale() { }

	internal void set_Fraction(double value) { }

	internal void set_Time(double value) { }

	internal void set_TimeScale(double value) { }

}

