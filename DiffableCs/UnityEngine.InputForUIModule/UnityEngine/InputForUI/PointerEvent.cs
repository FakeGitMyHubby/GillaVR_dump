namespace UnityEngine.InputForUI;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct PointerEvent : T
{
	[Flags]
	public enum Button : uint
	{
		None = null,
		Primary = null,
		FingerInTouch = null,
		PenTipInTouch = null,
		PenEraserInTouch = null,
		PenBarrelButton = null,
		MouseLeft = null,
		MouseRight = null,
		MouseMiddle = null,
		MouseForward = null,
		MouseBack = null,
	}

	public enum Direction : int
	{
		None = null,
		Left = null,
		Up = null,
		Right = null,
		Down = null,
		Next = null,
		Previous = null,
	}

	public enum Type : int
	{
		PointerMoved = null,
		Scroll = null,
		ButtonPressed = null,
		ButtonReleased = null,
		State = null,
		TouchCanceled = null,
		TrackedCanceled = null,
	}

	public Type type; //Field offset: 0x0
	public int pointerIndex; //Field offset: 0x4
	public Vector2 position; //Field offset: 0x8
	public Vector2 deltaPosition; //Field offset: 0x10
	public Vector3 worldPosition; //Field offset: 0x18
	public Quaternion worldOrientation; //Field offset: 0x24
	public float maxDistance; //Field offset: 0x34
	public Vector2 scroll; //Field offset: 0x38
	public int displayIndex; //Field offset: 0x40
	public Vector2 tilt; //Field offset: 0x44
	public float twist; //Field offset: 0x4C
	public float pressure; //Field offset: 0x50
	public bool isInverted; //Field offset: 0x54
	public Button button; //Field offset: 0x58
	public ButtonsState buttonsState; //Field offset: 0x5C
	public int clickCount; //Field offset: 0x60
	[CompilerGenerated]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private uint <playerId>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x78

	public float altitude
	{
		 get { } //Length: 60
	}

	public float azimuth
	{
		 get { } //Length: 8
	}

	public EventModifiers eventModifiers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EventSource eventSource
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool isPrimaryPointer
	{
		 get { } //Length: 32
	}

	public uint playerId
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DiscreteTime timestamp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Ray worldRay
	{
		 get { } //Length: 300
	}

	internal static Button ButtonFromButtonIndex(int index) { }

	public float get_altitude() { }

	public float get_azimuth() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EventModifiers get_eventModifiers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EventSource get_eventSource() { }

	public bool get_isPrimaryPointer() { }

	[CompilerGenerated]
	[IsReadOnly]
	public DiscreteTime get_timestamp() { }

	public Ray get_worldRay() { }

	[CompilerGenerated]
	public void set_eventModifiers(EventModifiers value) { }

	[CompilerGenerated]
	public void set_eventSource(EventSource value) { }

	[CompilerGenerated]
	public void set_playerId(uint value) { }

	[CompilerGenerated]
	public void set_timestamp(DiscreteTime value) { }

	public override string ToString() { }

}

