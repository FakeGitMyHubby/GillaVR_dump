namespace UnityEngine.UIElements;

[EventCategory(1)]
public abstract class PointerEventBase`1 : T2, T, T2
{
	private bool m_AltitudeNeedsConversion; //Field offset: 0x0
	[CompilerGenerated]
	private int <displayIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IMouseEvent <compatibilityMouseEvent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <radius>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <twist>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <tangentialPressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <pressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <deltaTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <recomputeTopElementUnderPointer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <isPrimary>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <pointerType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <pointerId>k__BackingField; //Field offset: 0x0
	private Vector2 m_Tilt; //Field offset: 0x0
	private bool m_TiltNeeded; //Field offset: 0x0
	private float m_AzimuthAngle; //Field offset: 0x0
	private float m_AltitudeAngle; //Field offset: 0x0
	private bool m_AzimuthNeedsConversion; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<Ray> <panelRay>k__BackingField; //Field offset: 0x0

	public float altitudeAngle
	{
		 get { } //Length: 108
		protected set { } //Length: 16
	}

	public bool altKey
	{
		 get { } //Length: 12
	}

	public float azimuthAngle
	{
		 get { } //Length: 64
		protected set { } //Length: 16
	}

	public int button
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int clickCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public bool commandKey
	{
		 get { } //Length: 12
	}

	internal IMouseEvent compatibilityMouseEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool ctrlKey
	{
		 get { } //Length: 12
	}

	public override IEventHandler currentTarget
	{
		 get { } //Length: 20
		internal set { } //Length: 192
	}

	public Vector3 deltaPosition
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		protected set { } //Length: 12
	}

	public float deltaTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	internal int displayIndex
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool isPrimary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector3 localPosition
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		protected set { } //Length: 12
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	internal Nullable<Ray> panelRay
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		 set { } //Length: 28
	}

	public PenStatus penStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int pointerId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public string pointerType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector3 position
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		protected set { } //Length: 12
	}

	public int pressedButtons
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public float pressure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector2 radius
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector2 radiusVariance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	internal bool recomputeTopElementUnderPointer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool shiftKey
	{
		 get { } //Length: 12
	}

	public float tangentialPressure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector2 tilt
	{
		 get { } //Length: 224
		protected set { } //Length: 16
	}

	public float twist
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	private IMouseEvent UnityEngine.UIElements.IPointerEventInternal.compatibilityMouseEvent
	{
		 get { } //Length: 8
	}

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.deltaPosition
	{
		 set { } //Length: 12
	}

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.panelRay
	{
		 get { } //Length: 24
	}

	protected PointerEventBase`1() { }

	private static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth) { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public float get_altitudeAngle() { }

	public bool get_altKey() { }

	public float get_azimuthAngle() { }

	[CompilerGenerated]
	public int get_button() { }

	[CompilerGenerated]
	public int get_clickCount() { }

	public bool get_commandKey() { }

	[CompilerGenerated]
	internal IMouseEvent get_compatibilityMouseEvent() { }

	public bool get_ctrlKey() { }

	public override IEventHandler get_currentTarget() { }

	[CompilerGenerated]
	public Vector3 get_deltaPosition() { }

	[CompilerGenerated]
	public float get_deltaTime() { }

	[CompilerGenerated]
	public bool get_isPrimary() { }

	[CompilerGenerated]
	public Vector3 get_localPosition() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	[CompilerGenerated]
	internal Nullable<Ray> get_panelRay() { }

	[CompilerGenerated]
	public PenStatus get_penStatus() { }

	[CompilerGenerated]
	public int get_pointerId() { }

	[CompilerGenerated]
	public string get_pointerType() { }

	[CompilerGenerated]
	public Vector3 get_position() { }

	[CompilerGenerated]
	public int get_pressedButtons() { }

	[CompilerGenerated]
	public float get_pressure() { }

	[CompilerGenerated]
	public Vector2 get_radius() { }

	[CompilerGenerated]
	public Vector2 get_radiusVariance() { }

	[CompilerGenerated]
	internal bool get_recomputeTopElementUnderPointer() { }

	public bool get_shiftKey() { }

	[CompilerGenerated]
	public float get_tangentialPressure() { }

	public Vector2 get_tilt() { }

	[CompilerGenerated]
	public float get_twist() { }

	internal static T GetPooled(PenData pen, EventModifiers modifiers, int displayIndex) { }

	public static T GetPooled(Event systemEvent) { }

	internal static T GetPooled(PointerEvent pointerEvent, Vector3 position, int pointerId, float deltaTime) { }

	internal static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId) { }

	internal static T GetPooled(EventType eventType, Vector3 mousePosition, Vector2 delta, int button, int clickCount, EventModifiers modifiers, int displayIndex) { }

	internal static T GetPooled(Touch touch, int pointerId, EventModifiers modifiers, int displayIndex) { }

	public static T GetPooled(IPointerEvent triggerEvent) { }

	internal virtual IMouseEvent GetPooledCompatibilityMouseEvent() { }

	protected override void Init() { }

	private static bool IsMouse(Event systemEvent) { }

	private static bool IsTouch(Event systemEvent) { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	protected void set_altitudeAngle(float value) { }

	protected void set_azimuthAngle(float value) { }

	[CompilerGenerated]
	protected void set_button(int value) { }

	[CompilerGenerated]
	protected void set_clickCount(int value) { }

	[CompilerGenerated]
	internal void set_compatibilityMouseEvent(IMouseEvent value) { }

	internal override void set_currentTarget(IEventHandler value) { }

	[CompilerGenerated]
	protected void set_deltaPosition(Vector3 value) { }

	[CompilerGenerated]
	protected void set_deltaTime(float value) { }

	[CompilerGenerated]
	internal void set_displayIndex(int value) { }

	[CompilerGenerated]
	protected void set_isPrimary(bool value) { }

	[CompilerGenerated]
	protected void set_localPosition(Vector3 value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

	[CompilerGenerated]
	internal void set_panelRay(Nullable<Ray> value) { }

	[CompilerGenerated]
	protected void set_penStatus(PenStatus value) { }

	[CompilerGenerated]
	protected void set_pointerId(int value) { }

	[CompilerGenerated]
	protected void set_pointerType(string value) { }

	[CompilerGenerated]
	protected void set_position(Vector3 value) { }

	[CompilerGenerated]
	protected void set_pressedButtons(int value) { }

	[CompilerGenerated]
	protected void set_pressure(float value) { }

	[CompilerGenerated]
	protected void set_radius(Vector2 value) { }

	[CompilerGenerated]
	protected void set_radiusVariance(Vector2 value) { }

	[CompilerGenerated]
	internal void set_recomputeTopElementUnderPointer(bool value) { }

	[CompilerGenerated]
	protected void set_tangentialPressure(float value) { }

	protected void set_tilt(Vector2 value) { }

	[CompilerGenerated]
	protected void set_twist(float value) { }

	private static float TiltToAltitude(Vector2 tilt) { }

	private static float TiltToAzimuth(Vector2 tilt) { }

	private IMouseEvent UnityEngine.UIElements.IPointerEventInternal.get_compatibilityMouseEvent() { }

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

