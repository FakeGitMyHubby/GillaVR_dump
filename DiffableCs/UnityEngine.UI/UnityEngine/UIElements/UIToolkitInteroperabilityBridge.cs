namespace UnityEngine.UIElements;

internal class UIToolkitInteroperabilityBridge
{
	[Flags]
	public enum EventHandlerTypes : int
	{
		ScreenOverlay = null,
		WorldSpace = null,
	}

	private class PointerEvent : IEnumerable<TSource>
	{
		[CompilerGenerated]
		private int <pointerId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <pointerType>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private bool <isPrimary>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <button>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private int <pressedButtons>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private Vector3 <position>k__BackingField; //Field offset: 0x2C
		[CompilerGenerated]
		private Vector3 <localPosition>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x44
		[CompilerGenerated]
		private float <deltaTime>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private int <clickCount>k__BackingField; //Field offset: 0x54
		[CompilerGenerated]
		private float <pressure>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private float <tangentialPressure>k__BackingField; //Field offset: 0x5C
		[CompilerGenerated]
		private float <altitudeAngle>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		private float <azimuthAngle>k__BackingField; //Field offset: 0x64
		[CompilerGenerated]
		private float <twist>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private Vector2 <tilt>k__BackingField; //Field offset: 0x6C
		[CompilerGenerated]
		private PenStatus <penStatus>k__BackingField; //Field offset: 0x74
		[CompilerGenerated]
		private Vector2 <radius>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private Vector3 <screenPosition>k__BackingField; //Field offset: 0x8C
		[CompilerGenerated]
		private Vector3 <screenDelta>k__BackingField; //Field offset: 0x98
		[CompilerGenerated]
		private Ray <worldRay>k__BackingField; //Field offset: 0xA4
		[CompilerGenerated]
		private IPanelComponent <panelComponent>k__BackingField; //Field offset: 0xC0
		internal IEventHandler m_elementTarget; //Field offset: 0xC8
		internal IEventHandler m_elementUnderPointer; //Field offset: 0xD0

		public bool actionKey
		{
			 get { } //Length: 148
		}

		public float altitudeAngle
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool altKey
		{
			 get { } //Length: 12
		}

		public float azimuthAngle
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int button
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int clickCount
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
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
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			private set { } //Length: 12
		}

		public float deltaTime
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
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
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector3 localPosition
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			private set { } //Length: 12
		}

		public EventModifiers modifiers
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public IPanelComponent panelComponent
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public PenStatus penStatus
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int pointerId
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public string pointerType
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector3 position
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			private set { } //Length: 12
		}

		public int pressedButtons
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public float pressure
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector2 radius
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector2 radiusVariance
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Vector3 screenDelta
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			private set { } //Length: 12
		}

		public Vector3 screenPosition
		{
			[CompilerGenerated]
			 get { } //Length: 12
			[CompilerGenerated]
			private set { } //Length: 12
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
			private set { } //Length: 8
		}

		public Vector2 tilt
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public float twist
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Ray worldRay
		{
			[CompilerGenerated]
			 get { } //Length: 20
			[CompilerGenerated]
			private set { } //Length: 20
		}

		public PointerEvent() { }

		[CompilerGenerated]
		internal static bool <Read>g__InRange|112_0(int i, int start, int count) { }

		public bool ComputeTarget(IRuntimePanel panel) { }

		public bool get_actionKey() { }

		[CompilerGenerated]
		public float get_altitudeAngle() { }

		public bool get_altKey() { }

		[CompilerGenerated]
		public float get_azimuthAngle() { }

		[CompilerGenerated]
		public int get_button() { }

		[CompilerGenerated]
		public int get_clickCount() { }

		public bool get_commandKey() { }

		public bool get_ctrlKey() { }

		[CompilerGenerated]
		public Vector3 get_deltaPosition() { }

		[CompilerGenerated]
		public float get_deltaTime() { }

		public VisualElement get_elementTarget() { }

		public VisualElement get_elementUnderPointer() { }

		[CompilerGenerated]
		public bool get_isPrimary() { }

		[CompilerGenerated]
		public Vector3 get_localPosition() { }

		[CompilerGenerated]
		public EventModifiers get_modifiers() { }

		[CompilerGenerated]
		public IPanelComponent get_panelComponent() { }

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
		public Vector3 get_screenDelta() { }

		[CompilerGenerated]
		public Vector3 get_screenPosition() { }

		public bool get_shiftKey() { }

		[CompilerGenerated]
		public float get_tangentialPressure() { }

		[CompilerGenerated]
		public Vector2 get_tilt() { }

		[CompilerGenerated]
		public float get_twist() { }

		[CompilerGenerated]
		public Ray get_worldRay() { }

		public void Read(PanelEventHandler self, PointerEventData eventData, PointerEventType eventType) { }

		[CompilerGenerated]
		private void set_altitudeAngle(float value) { }

		[CompilerGenerated]
		private void set_azimuthAngle(float value) { }

		[CompilerGenerated]
		private void set_button(int value) { }

		[CompilerGenerated]
		private void set_clickCount(int value) { }

		[CompilerGenerated]
		private void set_deltaPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_deltaTime(float value) { }

		[CompilerGenerated]
		private void set_isPrimary(bool value) { }

		[CompilerGenerated]
		private void set_localPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_modifiers(EventModifiers value) { }

		[CompilerGenerated]
		private void set_panelComponent(IPanelComponent value) { }

		[CompilerGenerated]
		private void set_penStatus(PenStatus value) { }

		[CompilerGenerated]
		private void set_pointerId(int value) { }

		[CompilerGenerated]
		private void set_pointerType(string value) { }

		[CompilerGenerated]
		private void set_position(Vector3 value) { }

		[CompilerGenerated]
		private void set_pressedButtons(int value) { }

		[CompilerGenerated]
		private void set_pressure(float value) { }

		[CompilerGenerated]
		private void set_radius(Vector2 value) { }

		[CompilerGenerated]
		private void set_radiusVariance(Vector2 value) { }

		[CompilerGenerated]
		private void set_screenDelta(Vector3 value) { }

		[CompilerGenerated]
		private void set_screenPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_tangentialPressure(float value) { }

		[CompilerGenerated]
		private void set_tilt(Vector2 value) { }

		[CompilerGenerated]
		private void set_twist(float value) { }

		[CompilerGenerated]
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

