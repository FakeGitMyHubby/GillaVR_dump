namespace Fusion;

public class RangeExAttribute : DrawerPropertyAttribute
{
	private readonly double <Max>k__BackingField; //Field offset: 0x18
	private readonly double <Min>k__BackingField; //Field offset: 0x20
	public bool ClampMin; //Field offset: 0x28
	public bool ClampMax; //Field offset: 0x29
	public bool UseSlider; //Field offset: 0x2A
	public double[] Values; //Field offset: 0x30

	public double Max
	{
		 get { } //Length: 8
	}

	public double Min
	{
		 get { } //Length: 8
	}

	public RangeExAttribute(double min, double max) { }

	public double get_Max() { }

	public double get_Min() { }

}

