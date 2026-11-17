namespace UnityEngine.UIElements;

internal class RuntimePanel : BaseRuntimePanel, T, U, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public Action a; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal void <.ctor>b__0(FocusEvent e) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private class EventCallbackWrapper : T2
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass146_0
		{
			public Func<Vector2, Vector2> screenToPanelSpaceFunction; //Field offset: 0x10

			public <>c__DisplayClass146_0() { }

			internal Vector3 <SetScreenToPanelSpaceFunction>b__0(Vector2 p) { }

		}

		[Nullable(0)]
		public readonly EventCallback<FocusEvent> WrappedCallback; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 96
		}

		[NullableContext(0)]
		internal EventCallbackWrapper(Action a) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(EventCallbackWrapper other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override int GetHashCode() { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public override string ToString() { }

	}

	internal static readonly EventDispatcher s_EventDispatcher; //Field offset: 0x0
	private static readonly List<IPanelComponent> s_EmptyPanelComponentList; //Field offset: 0x8
	private static Dictionary<Action, EventCallbackWrapper> registeredCallback; //Field offset: 0x10
	private readonly PanelSettings m_PanelSettings; //Field offset: 0x218

	public PanelSettings panelSettings
	{
		 get { } //Length: 8
	}

	private bool UnityEngine.UIElements.IRuntimePanel.disposed
	{
		 get { } //Length: 8
	}

	private bool UnityEngine.UIElements.IRuntimePanel.isFlat
	{
		 get { } //Length: 32
	}

	private string UnityEngine.UIElements.IRuntimePanel.name
	{
		 get { } //Length: 8
	}

	private int UnityEngine.UIElements.IRuntimePanel.resolvedSortingIndex
	{
		 get { } //Length: 8
	}

	private float UnityEngine.UIElements.IRuntimePanel.sortingPriority
	{
		 get { } //Length: 8
	}

	private int UnityEngine.UIElements.IRuntimePanel.targetDisplay
	{
		 get { } //Length: 8
	}

	private IEventHandler UnityEngine.UIElements.IRuntimePanel.visualTree_as_IEventHandler
	{
		 get { } //Length: 16
	}

	private static RuntimePanel() { }

	private RuntimePanel(ScriptableObject ownerObject) { }

	public static RuntimePanel Create(ScriptableObject ownerObject) { }

	public PanelSettings get_panelSettings() { }

	private void OnElementFocus(FocusEvent evt) { }

	private void UnityEngine.UIElements.IRuntimePanel.Blur() { }

	private void UnityEngine.UIElements.IRuntimePanel.CommitElementUnderPointers() { }

	private void UnityEngine.UIElements.IRuntimePanel.Focus() { }

	private bool UnityEngine.UIElements.IRuntimePanel.get_disposed() { }

	private bool UnityEngine.UIElements.IRuntimePanel.get_isFlat() { }

	private string UnityEngine.UIElements.IRuntimePanel.get_name() { }

	private int UnityEngine.UIElements.IRuntimePanel.get_resolvedSortingIndex() { }

	private float UnityEngine.UIElements.IRuntimePanel.get_sortingPriority() { }

	private int UnityEngine.UIElements.IRuntimePanel.get_targetDisplay() { }

	private IEventHandler UnityEngine.UIElements.IRuntimePanel.get_visualTree_as_IEventHandler() { }

	private IEventHandler UnityEngine.UIElements.IRuntimePanel.GetLeafFocusedElement() { }

	private IEventHandler UnityEngine.UIElements.IRuntimePanel.Pick(Vector2 point, int pointerId) { }

	private void UnityEngine.UIElements.IRuntimePanel.PointerEntersPanel(int pointerId, Vector3 position) { }

	private void UnityEngine.UIElements.IRuntimePanel.PointerLeavesPanel(int pointerId) { }

	private void UnityEngine.UIElements.IRuntimePanel.RegisterRootFocusCallback(Action callback) { }

	private bool UnityEngine.UIElements.IRuntimePanel.ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector3 panelPosition, bool allowOutside) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendKeyboardEvent(bool isKeyDown, char character, KeyCode keyCode, EventModifiers modifiers, IEventHandler target) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendNavigationEvent(NavigationEventType eventType, IEventHandler target, NavigationDeviceType deviceType, EventModifiers modifiers, Vector2 moveVector, NavigationMoveDirection moveDirection) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendPointerCancelEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendPointerDownEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer, Camera camera) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendPointerMoveEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendPointerUpEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	private bool UnityEngine.UIElements.IRuntimePanel.SendWheelEvent(Vector2 uitkScrollDelta, IPointerEvent eventData) { }

	private void UnityEngine.UIElements.IRuntimePanel.SetTopElementUnderPointer(int pointerId, IEventHandler element, Vector2 position) { }

	private void UnityEngine.UIElements.IRuntimePanel.UnregisterRootFocusCallback(Action callback) { }

	internal override void Update() { }

	private void UpdatePointerEventTarget(TPointerEvent e, IPointerEvent eventData, IEventHandler target, IEventHandler underPointer) { }

}

