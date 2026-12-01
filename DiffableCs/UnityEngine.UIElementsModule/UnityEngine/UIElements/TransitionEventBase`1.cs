namespace UnityEngine.UIElements;

public abstract class TransitionEventBase`1
{
	private readonly StylePropertyNameCollection <stylePropertyNames>k__BackingField; //Field offset: 0x0
	private double <elapsedTime>k__BackingField; //Field offset: 0x0

	protected double elapsedTime
	{
		 set { } //Length: 8
	}

	public StylePropertyNameCollection stylePropertyNames
	{
		 get { } //Length: 8
	}

	protected TransitionEventBase`1() { }

	public StylePropertyNameCollection get_stylePropertyNames() { }

	public static T GetPooled(StylePropertyName stylePropertyName, double elapsedTime) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected void set_elapsedTime(double value) { }

}

