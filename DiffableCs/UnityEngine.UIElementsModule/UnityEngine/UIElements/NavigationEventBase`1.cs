namespace UnityEngine.UIElements;

[EventCategory(14)]
public abstract class NavigationEventBase`1
{
	[CompilerGenerated]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private NavigationDeviceType <deviceType>k__BackingField; //Field offset: 0x0

	internal NavigationDeviceType deviceType
	{
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public bool shiftKey
	{
		 get { } //Length: 12
	}

	protected NavigationEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal NavigationDeviceType get_deviceType() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal static T GetPooled(NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_deviceType(NavigationDeviceType value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

}

