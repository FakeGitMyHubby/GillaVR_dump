namespace UnityEngine.UIElements;

internal class UIToolkitInteroperabilityBridge
{
	public enum EventHandlerTypes : int
	{
		ScreenOverlay = null,
		WorldSpace = null,
	}

	private class PointerEvent : T
	{
		private int <pointerId>k__BackingField; //Field offset: 0x10
		private string <pointerType>k__BackingField; //Field offset: 0x18
		private bool <isPrimary>k__BackingField; //Field offset: 0x20
		private int <button>k__BackingField; //Field offset: 0x24
		private int <pressedButtons>k__BackingField; //Field offset: 0x28
		private Vector3 <position>k__BackingField; //Field offset: 0x2C
		private Vector3 <localPosition>k__BackingField; //Field offset: 0x38
		private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x44
		private float <deltaTime>k__BackingField; //Field offset: 0x50
		private int <clickCount>k__BackingField; //Field offset: 0x54
		private float <pressure>k__BackingField; //Field offset: 0x58
		private float <tangentialPressure>k__BackingField; //Field offset: 0x5C
		private float <altitudeAngle>k__BackingField; //Field offset: 0x60
		private float <azimuthAngle>k__BackingField; //Field offset: 0x64
		private float <twist>k__BackingField; //Field offset: 0x68
		private Vector2 <tilt>k__BackingField; //Field offset: 0x6C
		private PenStatus <penStatus>k__BackingField; //Field offset: 0x74
		private Vector2 <radius>k__BackingField; //Field offset: 0x78
		private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x80
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x88
		private Vector3 <screenPosition>k__BackingField; //Field offset: 0x8C
		private Vector3 <screenDelta>k__BackingField; //Field offset: 0x98
		private Ray <worldRay>k__BackingField; //Field offset: 0xA4
		private IPanelComponent <panelComponent>k__BackingField; //Field offset: 0xC0
		internal IEventHandler m_elementTarget; //Field offset: 0xC8
		internal IEventHandler m_elementUnderPointer; //Field offset: 0xD0

		public bool actionKey
		{
			 get { } //Length: 148
		}

		public float altitudeAngle
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public bool altKey
		{
			 get { } //Length: 12
		}

		public float azimuthAngle
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public int button
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public int clickCount
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public bool commandKey
		{
			 get { } //Length: 12
		}

		public bool ctrlKey
		{
			 get { } //Length: 12
		}

		public Vector3 deltaPosition
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		public float deltaTime
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public VisualElement elementTarget
		{
			 get { } //Length: 120
		}

		public VisualElement elementUnderPointer
		{
			 get { } //Length: 120
		}

		public bool isPrimary
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector3 localPosition
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		public EventModifiers modifiers
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public IPanelComponent panelComponent
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public PenStatus penStatus
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public int pointerId
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public string pointerType
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector3 position
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		public int pressedButtons
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public float pressure
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector2 radius
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector2 radiusVariance
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector3 screenDelta
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		public Vector3 screenPosition
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		public bool shiftKey
		{
			 get { } //Length: 12
		}

		public float tangentialPressure
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Vector2 tilt
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public float twist
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Ray worldRay
		{
			 get { } //Length: 20
			private set { } //Length: 20
		}

		public PointerEvent() { }

		internal static bool <Read>g__InRange|112_0(int i, int start, int count) { }

		public bool ComputeTarget(IRuntimePanel panel) { }

		public bool get_actionKey() { }

		public float get_altitudeAngle() { }

		public bool get_altKey() { }

		public float get_azimuthAngle() { }

		public int get_button() { }

		public int get_clickCount() { }

		public bool get_commandKey() { }

		public bool get_ctrlKey() { }

		public Vector3 get_deltaPosition() { }

		public float get_deltaTime() { }

		public VisualElement get_elementTarget() { }

		public VisualElement get_elementUnderPointer() { }

		public bool get_isPrimary() { }

		public Vector3 get_localPosition() { }

		public EventModifiers get_modifiers() { }

		public IPanelComponent get_panelComponent() { }

		public PenStatus get_penStatus() { }

		public int get_pointerId() { }

		public string get_pointerType() { }

		public Vector3 get_position() { }

		public int get_pressedButtons() { }

		public float get_pressure() { }

		public Vector2 get_radius() { }

		public Vector2 get_radiusVariance() { }

		public Vector3 get_screenDelta() { }

		public Vector3 get_screenPosition() { }

		public bool get_shiftKey() { }

		public float get_tangentialPressure() { }

		public Vector2 get_tilt() { }

		public float get_twist() { }

		public Ray get_worldRay() { }

		public void Read(PanelEventHandler self, PointerEventData eventData, PointerEventType eventType) { }

		private void set_altitudeAngle(float value) { }

		private void set_azimuthAngle(float value) { }

		private void set_button(int value) { }

		private void set_clickCount(int value) { }

		private void set_deltaPosition(Vector3 value) { }

		private void set_deltaTime(float value) { }

		private void set_isPrimary(bool value) { }

		private void set_localPosition(Vector3 value) { }

		private void set_modifiers(EventModifiers value) { }

		private void set_panelComponent(IPanelComponent value) { }

		private void set_penStatus(PenStatus value) { }

		private void set_pointerId(int value) { }

		private void set_pointerType(string value) { }

		private void set_position(Vector3 value) { }

		private void set_pressedButtons(int value) { }

		private void set_pressure(float value) { }

		private void set_radius(Vector2 value) { }

		private void set_radiusVariance(Vector2 value) { }

		private void set_screenDelta(Vector3 value) { }

		private void set_screenPosition(Vector3 value) { }

		private void set_tangentialPressure(float value) { }

		private void set_tilt(Vector2 value) { }

		private void set_twist(float value) { }

		private void set_worldRay(Ray value) { }

	}

	private EventSystem m_EventSystem; //Field offset: 0x10
	private bool m_OverrideUIToolkitEvents; //Field offset: 0x18
	private EventHandlerTypes m_HandlerTypes; //Field offset: 0x1C
	private LayerMask m_WorldPickingLayers; //Field offset: 0x20
	private float m_WorldPickingMaxDistance; //Field offset: 0x24
	private bool m_CreateDefaultPanelComponents; //Field offset: 0x28
	private bool m_Started; //Field offset: 0x29
	private bool m_Enabled; //Field offset: 0x2A
	private bool m_IsTrackingPanels; //Field offset: 0x2B
	private GameObject m_WorldSpaceGo; //Field offset: 0x30
	private bool m_PendingRegistration; //Field offset: 0x38
	private readonly HashSet<IRuntimePanel> trackedPanels; //Field offset: 0x40
	private readonly Dictionary<object, Action> destroyedActions; //Field offset: 0x48
	private PanelInputSettings m_InputSettings; //Field offset: 0x50
	private bool m_OldOverrideUIToolkitEvents; //Field offset: 0x70
	private EventHandlerTypes m_OldHandlerTypes; //Field offset: 0x74
	private bool m_OldCreateDefaultPanelComponents; //Field offset: 0x78
	private bool m_OldDefaultEventCameraIsMainCamera; //Field offset: 0x79
	private long m_OldEventCamerasHash; //Field offset: 0x80
	private List<IRuntimePanel> m_PanelsToRemove; //Field offset: 0x88

	public bool createDefaultPanelComponents
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal EventSystem eventSystem
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public EventHandlerTypes handlerTypes
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool overrideUIToolkitEvents
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	private bool shouldTrackPanels
	{
		 get { } //Length: 48
	}

	public int worldPickingLayers
	{
		 get { } //Length: 8
		internal set { } //Length: 32
	}

	public float worldPickingMaxDistance
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public UIToolkitInteroperabilityBridge() { }

	private void Apply(IPanelInputProvider input) { }

	private void ApplyCameraProperties() { }

	private void ApplyOtherProperties() { }

	private void ApplyOverrideUIToolkitEvents() { }

	private void CreatePanelGameObject(IRuntimePanel panel) { }

	private void CreateWorldSpacePanelGameObject() { }

	private void DestroyPanelGameObject(IRuntimePanel panel) { }

	private void DestroyWorldSpacePanelGameObject() { }

	public bool get_createDefaultPanelComponents() { }

	internal EventSystem get_eventSystem() { }

	public EventHandlerTypes get_handlerTypes() { }

	public bool get_overrideUIToolkitEvents() { }

	private bool get_shouldTrackPanels() { }

	public int get_worldPickingLayers() { }

	public float get_worldPickingMaxDistance() { }

	public void OnDisable() { }

	public void OnEnable() { }

	internal void set_createDefaultPanelComponents(bool value) { }

	internal void set_eventSystem(EventSystem value) { }

	internal void set_handlerTypes(EventHandlerTypes value) { }

	internal void set_overrideUIToolkitEvents(bool value) { }

	internal void set_worldPickingLayers(int value) { }

	internal void set_worldPickingMaxDistance(float value) { }

	public void Start() { }

	private void StartTrackingPanel(IRuntimePanel panel) { }

	private void StartTrackingUIToolkitPanels() { }

	private void StopTrackingUIToolkitPanels() { }

	public void Update() { }

	private void UpdatePanelGameObject(IRuntimePanel panel) { }

	private void UpdatePanelGameObjects() { }

	private void UpdatePanelTracking() { }

}

