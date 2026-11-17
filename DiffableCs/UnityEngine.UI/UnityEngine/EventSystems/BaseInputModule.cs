namespace UnityEngine.EventSystems;

[RequireComponent(typeof(EventSystem))]
public abstract class BaseInputModule : UIBehaviour
{
	protected List<RaycastResult> m_RaycastResultCache; //Field offset: 0x20
	[SerializeField]
	private bool m_SendPointerHoverToParent; //Field offset: 0x28
	private AxisEventData m_AxisEventData; //Field offset: 0x30
	private EventSystem m_EventSystem; //Field offset: 0x38
	private BaseEventData m_BaseEventData; //Field offset: 0x40
	protected BaseInput m_InputOverride; //Field offset: 0x48
	private BaseInput m_DefaultInput; //Field offset: 0x50

	protected EventSystem eventSystem
	{
		 get { } //Length: 8
	}

	public BaseInput input
	{
		 get { } //Length: 476
	}

	public BaseInput inputOverride
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected internal bool sendPointerHoverToParent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected BaseInputModule() { }

	public virtual void ActivateModule() { }

	public virtual Vector2 ConvertPointerEventScrollDeltaToTicks(Vector2 scrollDelta) { }

	public virtual int ConvertUIToolkitPointerId(PointerEventData sourcePointerData) { }

	public virtual void DeactivateModule() { }

	protected static MoveDirection DetermineMoveDirection(float x, float y, float deadZone) { }

	protected static MoveDirection DetermineMoveDirection(float x, float y) { }

	protected static GameObject FindCommonRoot(GameObject g1, GameObject g2) { }

	protected static RaycastResult FindFirstRaycast(List<RaycastResult> candidates) { }

	protected EventSystem get_eventSystem() { }

	public BaseInput get_input() { }

	public BaseInput get_inputOverride() { }

	protected internal bool get_sendPointerHoverToParent() { }

	protected virtual AxisEventData GetAxisEventData(float x, float y, float moveDeadZone) { }

	protected virtual BaseEventData GetBaseEventData() { }

	public virtual NavigationDeviceType GetNavigationEventDeviceType(BaseEventData eventData) { }

	protected void HandlePointerExitAndEnter(PointerEventData currentPointerData, GameObject newEnterTarget) { }

	public virtual bool IsModuleSupported() { }

	public virtual bool IsPointerOverGameObject(int pointerId) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void Process() { }

	public void set_inputOverride(BaseInput value) { }

	protected internal void set_sendPointerHoverToParent(bool value) { }

	public virtual bool ShouldActivateModule() { }

	public virtual void UpdateModule() { }

}

