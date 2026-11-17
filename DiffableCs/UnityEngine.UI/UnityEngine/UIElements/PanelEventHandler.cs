namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Event Handler (UI Toolkit)")]
[UGUIHelpURL("PanelEventHandler")]
public class PanelEventHandler : UIBehaviour, T, IEnumerable<TSource>, T, IEnumerable<TSource>, T, IEnumerable<TSource>, T, IEnumerable<TSource>, T, IEnumerable<TValue>, T, IEnumerable<T>, T, IEnumerable<T>
{
	[CompilerGenerated]
	private sealed class <Start>d__2 : T, IEnumerable<TResult>, T
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public T tweenInfo; //Field offset: 0x0
		private float <elapsedTime>5__2; //Field offset: 0x0

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Start>d__2(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private enum PointerEventType : int
	{
		Default = null,
		Down = null,
		Up = null,
	}

	private static EventModifiers s_Modifiers; //Field offset: 0x0
	private IRuntimePanel m_Panel; //Field offset: 0x20
	private readonly PointerEvent m_PointerEvent; //Field offset: 0x28
	private readonly List<PointerEventData> m_ContainedPointers; //Field offset: 0x30
	private float m_LastClickTime; //Field offset: 0x38
	private bool m_Selecting; //Field offset: 0x3C
	private Event m_Event; //Field offset: 0x40

	private IEventHandler currentFocusedElement
	{
		 get { } //Length: 176
	}

	private EventSystem eventSystem
	{
		 get { } //Length: 276
	}

	private bool isCurrentFocusedPanel
	{
		 get { } //Length: 196
	}

	public IPanel panel
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	private GameObject selectableGameObject
	{
		 get { } //Length: 176
	}

	public PanelEventHandler() { }

	private IEventHandler get_currentFocusedElement() { }

	private EventSystem get_eventSystem() { }

	private bool get_isCurrentFocusedPanel() { }

	public IPanel get_panel() { }

	private GameObject get_selectableGameObject() { }

	private NavigationDeviceType GetDeviceType(BaseEventData eventData) { }

	private void LateUpdate() { }

	public void OnCancel(BaseEventData eventData) { }

	public void OnDeselect(BaseEventData eventData) { }

	protected override void OnDisable() { }

	private void OnElementFocus() { }

	protected override void OnEnable() { }

	public void OnMove(AxisEventData eventData) { }

	private void OnPanelDestroyed() { }

	public void OnPointerClick(PointerEventData eventData) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerMove(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	public void OnScroll(PointerEventData eventData) { }

	public void OnSelect(BaseEventData eventData) { }

	public void OnSubmit(BaseEventData eventData) { }

	private void ProcessImguiEvents(IEventHandler target) { }

	private void ProcessKeyboardEvent(Event e, IEventHandler target) { }

	private void ProcessTabEvent(Event e, IEventHandler target) { }

	private bool ReadPointerData(PointerEvent pe, PointerEventData eventData, PointerEventType eventType = null) { }

	private void RegisterCallbacks() { }

	private void SendKeyDownEvent(Event e, IEventHandler target) { }

	private void SendKeyUpEvent(Event e, IEventHandler target) { }

	private void SendTabEvent(Event e, NavigationMoveDirection direction, IEventHandler target) { }

	public void set_panel(IPanel value) { }

	private void UnregisterCallbacks() { }

	public void Update() { }

	private void UpdateWorldSpacePointers() { }

}

