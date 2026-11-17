namespace UnityEngine.UIElements;

[EventCategory(1)]
public abstract class PointerCaptureEventBase`1
{
	[CompilerGenerated]
	private IEventHandler <relatedTarget>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <pointerId>k__BackingField; //Field offset: 0x0

	public int pointerId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private IEventHandler relatedTarget
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected PointerCaptureEventBase`1() { }

	[CompilerGenerated]
	public int get_pointerId() { }

	public static T GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_pointerId(int value) { }

	[CompilerGenerated]
	private void set_relatedTarget(IEventHandler value) { }

}

