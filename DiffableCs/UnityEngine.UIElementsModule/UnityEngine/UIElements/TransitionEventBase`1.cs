namespace UnityEngine.UIElements;

[EventCategory(13)]
public abstract class TransitionEventBase`1
{
	[CompilerGenerated]
	private readonly StylePropertyNameCollection <stylePropertyNames>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private double <elapsedTime>k__BackingField; //Field offset: 0x0

	protected double elapsedTime
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StylePropertyNameCollection stylePropertyNames
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected TransitionEventBase`1() { }

	[CompilerGenerated]
	public StylePropertyNameCollection get_stylePropertyNames() { }

	public static T GetPooled(StylePropertyName stylePropertyName, double elapsedTime) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_elapsedTime(double value) { }

}

