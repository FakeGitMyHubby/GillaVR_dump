namespace UnityEngine.UIElements;

public abstract class NavigationEventBase`1
{
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	private NavigationDeviceType <deviceType>k__BackingField; //Field offset: 0x0

	internal NavigationDeviceType deviceType
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool shiftKey
	{
		 get { } //Length: 12
	}

	protected NavigationEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	internal NavigationDeviceType get_deviceType() { }

	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	internal static TLeaveEvent GetPooled(NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_deviceType(NavigationDeviceType value) { }

	protected void set_modifiers(EventModifiers value) { }

}

