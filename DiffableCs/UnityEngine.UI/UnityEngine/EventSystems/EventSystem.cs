namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Event System")]
[DisallowMultipleComponent]
[UGUIHelpURL("EventSystem")]
public class EventSystem : UIBehaviour
{
	public enum FramePressState : int
	{
		Pressed = null,
		Released = null,
		PressedAndReleased = null,
		NotChanged = null,
	}

	private static List<EventSystem> m_EventSystems; //Field offset: 0x0
	private static readonly Comparison<RaycastResult> s_RaycastComparer; //Field offset: 0x8
	private static Nullable<UIToolkitOverrideConfigOld> s_UIToolkitOverrideConfigOld; //Field offset: 0x10
	private List<BaseInputModule> m_SystemInputModules; //Field offset: 0x20
	private BaseInputModule m_CurrentInputModule; //Field offset: 0x28
	[FormerlySerializedAs("m_Selected")]
	[SerializeField]
	private GameObject m_FirstSelected; //Field offset: 0x30
	[SerializeField]
	private bool m_sendNavigationEvents; //Field offset: 0x38
	[SerializeField]
	private int m_DragThreshold; //Field offset: 0x3C
	private GameObject m_CurrentSelected; //Field offset: 0x40
	private bool m_HasFocus; //Field offset: 0x48
	private bool m_SelectionGuard; //Field offset: 0x49
	private BaseEventData m_DummyData; //Field offset: 0x50
	private UIToolkitInteroperabilityBridge m_UIToolkitInterop; //Field offset: 0x58

	public bool alreadySelecting
	{
		 get { } //Length: 8
	}

	private BaseEventData baseEventDataCache
	{
		 get { } //Length: 132
	}

	public static EventSystem current
	{
		 get { } //Length: 196
		 set { } //Length: 404
	}

	public BaseInputModule currentInputModule
	{
		 get { } //Length: 8
	}

	public GameObject currentSelectedGameObject
	{
		 get { } //Length: 8
	}

	public GameObject firstSelectedGameObject
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isFocused
	{
		 get { } //Length: 8
	}

	internal bool isOverridingUIToolkitEvents
	{
		 get { } //Length: 240
	}

	[Obsolete("lastSelectedGameObject is no longer supported")]
	public GameObject lastSelectedGameObject
	{
		 get { } //Length: 8
	}

	public int pixelDragThreshold
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool sendNavigationEvents
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal UIToolkitInteroperabilityBridge uiToolkitInterop
	{
		 get { } //Length: 8
	}

	private static EventSystem() { }

	protected EventSystem() { }

	private void ChangeEventModule(BaseInputModule module) { }

	public bool get_alreadySelecting() { }

	private BaseEventData get_baseEventDataCache() { }

	public static EventSystem get_current() { }

	public BaseInputModule get_currentInputModule() { }

	public GameObject get_currentSelectedGameObject() { }

	public GameObject get_firstSelectedGameObject() { }

	public bool get_isFocused() { }

	internal bool get_isOverridingUIToolkitEvents() { }

	public GameObject get_lastSelectedGameObject() { }

	public int get_pixelDragThreshold() { }

	public bool get_sendNavigationEvents() { }

	internal UIToolkitInteroperabilityBridge get_uiToolkitInterop() { }

	public bool IsPointerOverGameObject(int pointerId) { }

	public bool IsPointerOverGameObject() { }

	protected virtual void OnApplicationFocus(bool hasFocus) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults) { }

	private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs) { }

	public static void set_current(EventSystem value) { }

	public void set_firstSelectedGameObject(GameObject value) { }

	public void set_pixelDragThreshold(int value) { }

	public void set_sendNavigationEvents(bool value) { }

	public void SetSelectedGameObject(GameObject selected) { }

	public void SetSelectedGameObject(GameObject selected, BaseEventData pointer) { }

	[Obsolete("Use PanelInputConfiguration component instead.")]
	public static void SetUITookitEventSystemOverride(EventSystem activeEventSystem, bool sendEvents = null, bool createPanelGameObjectsOnStart = null) { }

	protected override void Start() { }

	private void TickModules() { }

	public override string ToString() { }

	protected virtual void Update() { }

	public void UpdateModules() { }

}

