namespace UnityEngine.UIElements;

public abstract class PointerEventBase`1 : IEnumerator<T>, T, IEnumerator<T>
{
	private bool m_AltitudeNeedsConversion; //Field offset: 0x0
	private int <displayIndex>k__BackingField; //Field offset: 0x0
	private IMouseEvent <compatibilityMouseEvent>k__BackingField; //Field offset: 0x0
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x0
	private Vector2 <radius>k__BackingField; //Field offset: 0x0
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x0
	private float <twist>k__BackingField; //Field offset: 0x0
	private float <tangentialPressure>k__BackingField; //Field offset: 0x0
	private float <pressure>k__BackingField; //Field offset: 0x0
	private int <clickCount>k__BackingField; //Field offset: 0x0
	private float <deltaTime>k__BackingField; //Field offset: 0x0
	private bool <recomputeTopElementUnderPointer>k__BackingField; //Field offset: 0x0
	private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x0
	private Vector3 <position>k__BackingField; //Field offset: 0x0
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	private int <button>k__BackingField; //Field offset: 0x0
	private bool <isPrimary>k__BackingField; //Field offset: 0x0
	private string <pointerType>k__BackingField; //Field offset: 0x0
	private int <pointerId>k__BackingField; //Field offset: 0x0
	private Vector2 m_Tilt; //Field offset: 0x0
	private bool m_TiltNeeded; //Field offset: 0x0
	private float m_AzimuthAngle; //Field offset: 0x0
	private float m_AltitudeAngle; //Field offset: 0x0
	private bool m_AzimuthNeedsConversion; //Field offset: 0x0
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x0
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
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int clickCount
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool commandKey
	{
		 get { } //Length: 12
	}

	internal IMouseEvent compatibilityMouseEvent
	{
		 get { } //Length: 8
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
		 get { } //Length: 12
		protected set { } //Length: 12
	}

	public float deltaTime
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	internal int displayIndex
	{
		 set { } //Length: 8
	}

	public bool isPrimary
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector3 localPosition
	{
		 get { } //Length: 12
		protected set { } //Length: 12
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	internal Nullable<Ray> panelRay
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public PenStatus penStatus
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int pointerId
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public string pointerType
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector3 position
	{
		 get { } //Length: 12
		protected set { } //Length: 12
	}

	public int pressedButtons
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public float pressure
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector2 radius
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector2 radiusVariance
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	internal bool recomputeTopElementUnderPointer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool shiftKey
	{
		 get { } //Length: 12
	}

	public float tangentialPressure
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector2 tilt
	{
		 get { } //Length: 224
		protected set { } //Length: 16
	}

	public float twist
	{
		 get { } //Length: 8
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

	public int get_button() { }

	public int get_clickCount() { }

	public bool get_commandKey() { }

	internal IMouseEvent get_compatibilityMouseEvent() { }

	public bool get_ctrlKey() { }

	public override IEventHandler get_currentTarget() { }

	public Vector3 get_deltaPosition() { }

	public float get_deltaTime() { }

	public bool get_isPrimary() { }

	public Vector3 get_localPosition() { }

	public EventModifiers get_modifiers() { }

	internal Nullable<Ray> get_panelRay() { }

	public PenStatus get_penStatus() { }

	public int get_pointerId() { }

	public string get_pointerType() { }

	public Vector3 get_position() { }

	public int get_pressedButtons() { }

	public float get_pressure() { }

	public Vector2 get_radius() { }

	public Vector2 get_radiusVariance() { }

	internal bool get_recomputeTopElementUnderPointer() { }

	public bool get_shiftKey() { }

	public float get_tangentialPressure() { }

	public Vector2 get_tilt() { }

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

	protected void set_button(int value) { }

	protected void set_clickCount(int value) { }

	internal void set_compatibilityMouseEvent(IMouseEvent value) { }

	internal override void set_currentTarget(IEventHandler value) { }

	protected void set_deltaPosition(Vector3 value) { }

	protected void set_deltaTime(float value) { }

	internal void set_displayIndex(int value) { }

	protected void set_isPrimary(bool value) { }

	protected void set_localPosition(Vector3 value) { }

	protected void set_modifiers(EventModifiers value) { }

	internal void set_panelRay(Nullable<Ray> value) { }

	protected void set_penStatus(PenStatus value) { }

	protected void set_pointerId(int value) { }

	protected void set_pointerType(string value) { }

	protected void set_position(Vector3 value) { }

	protected void set_pressedButtons(int value) { }

	protected void set_pressure(float value) { }

	protected void set_radius(Vector2 value) { }

	protected void set_radiusVariance(Vector2 value) { }

	internal void set_recomputeTopElementUnderPointer(bool value) { }

	protected void set_tangentialPressure(float value) { }

	protected void set_tilt(Vector2 value) { }

	protected void set_twist(float value) { }

	private static float TiltToAltitude(Vector2 tilt) { }

	private static float TiltToAzimuth(Vector2 tilt) { }

	private IMouseEvent UnityEngine.UIElements.IPointerEventInternal.get_compatibilityMouseEvent() { }

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

