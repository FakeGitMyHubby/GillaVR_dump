namespace UnityEngine.UIElements;

public abstract class PointerCaptureEventBase`1
{
	private IEventHandler <relatedTarget>k__BackingField; //Field offset: 0x0
	private int <pointerId>k__BackingField; //Field offset: 0x0

	public int pointerId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private IEventHandler relatedTarget
	{
		 set { } //Length: 8
	}

	protected PointerCaptureEventBase`1() { }

	public int get_pointerId() { }

	public static TSrcValue GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_pointerId(int value) { }

	private void set_relatedTarget(IEventHandler value) { }

}

