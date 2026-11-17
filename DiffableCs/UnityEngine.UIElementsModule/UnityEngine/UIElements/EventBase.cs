namespace UnityEngine.UIElements;

public abstract class EventBase : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExecuteCommandEvent <.cctor>b__0_0() { }

	}

	[Flags]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal enum EventPropagation : int
	{
		None = null,
		Bubbles = null,
		TricklesDown = null,
		IgnoreDisabledElements = null,
		BubblesOrTricklesDown = null,
	}

	private static long s_LastTypeId; //Field offset: 0x0
	private static ulong s_NextEventId; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <eventCategories>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <timestamp>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <eventId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <triggerEventId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private EventPropagation <propagation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LifeCycleStatus <lifeCycleStatus>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private VisualElement <elementTarget>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private PropagationPhase <propagationPhase>k__BackingField; //Field offset: 0x40
	private IEventHandler m_CurrentTarget; //Field offset: 0x48
	private Event m_ImguiEvent; //Field offset: 0x50
	[CompilerGenerated]
	private Vector2 <originalMousePosition>k__BackingField; //Field offset: 0x58

	public bool bubbles
	{
		 get { } //Length: 12
		protected set { } //Length: 16
	}

	internal bool bubblesOrTricklesDown
	{
		 get { } //Length: 16
	}

	public virtual IEventHandler currentTarget
	{
		 get { } //Length: 8
		internal set { } //Length: 252
	}

	public bool dispatch
	{
		 get { } //Length: 12
		internal set { } //Length: 32
	}

	private bool dispatched
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElement elementTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int eventCategories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ulong eventId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual long eventTypeId
	{
		 get { } //Length: 8
	}

	public bool ignoreDisabledElements
	{
		 get { } //Length: 12
		protected internal set { } //Length: 32
	}

	public Event imguiEvent
	{
		 get { } //Length: 24
		protected set { } //Length: 200
	}

	private bool imguiEventIsValid
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool isImmediatePropagationStopped
	{
		 get { } //Length: 12
		private set { } //Length: 32
	}

	public bool isPropagationStopped
	{
		 get { } //Length: 12
		private set { } //Length: 16
	}

	private LifeCycleStatus lifeCycleStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector2 originalMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected bool pooled
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool processed
	{
		 get { } //Length: 12
		private set { } //Length: 32
	}

	internal bool processedByFocusController
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool propagateToIMGUI
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal EventPropagation propagation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
		 set { } //Length: 8
	}

	internal PropagationPhase propagationPhase
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IEventHandler target
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public long timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool tricklesDown
	{
		 get { } //Length: 12
		protected set { } //Length: 32
	}

	private ulong triggerEventId
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal EventBase(EventCategory category) { }

	internal abstract void Acquire() { }

	internal void AssignTimeStamp(long time) { }

	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	public abstract void Dispose() { }

	public bool get_bubbles() { }

	internal bool get_bubblesOrTricklesDown() { }

	public virtual IEventHandler get_currentTarget() { }

	public bool get_dispatch() { }

	private bool get_dispatched() { }

	[CompilerGenerated]
	internal VisualElement get_elementTarget() { }

	[CompilerGenerated]
	internal int get_eventCategories() { }

	[CompilerGenerated]
	internal ulong get_eventId() { }

	public virtual long get_eventTypeId() { }

	public bool get_ignoreDisabledElements() { }

	public Event get_imguiEvent() { }

	private bool get_imguiEventIsValid() { }

	public bool get_isImmediatePropagationStopped() { }

	public bool get_isPropagationStopped() { }

	[CompilerGenerated]
	private LifeCycleStatus get_lifeCycleStatus() { }

	[CompilerGenerated]
	public Vector2 get_originalMousePosition() { }

	protected bool get_pooled() { }

	internal bool get_processed() { }

	internal bool get_processedByFocusController() { }

	internal bool get_propagateToIMGUI() { }

	[CompilerGenerated]
	internal EventPropagation get_propagation() { }

	public IEventHandler get_target() { }

	[CompilerGenerated]
	public long get_timestamp() { }

	public bool get_tricklesDown() { }

	protected virtual void Init() { }

	private void LocalInit() { }

	internal void MarkReceivedByDispatcher() { }

	protected internal virtual void PostDispatch(IPanel panel) { }

	[Obsolete("Override PostDispatch(IPanel panel) instead.")]
	protected virtual void PostDispatch() { }

	protected internal virtual void PreDispatch(IPanel panel) { }

	[Obsolete("Override PreDispatch(IPanel panel) instead.")]
	protected virtual void PreDispatch() { }

	protected static long RegisterEventType() { }

	protected void set_bubbles(bool value) { }

	internal virtual void set_currentTarget(IEventHandler value) { }

	internal void set_dispatch(bool value) { }

	private void set_dispatched(bool value) { }

	[CompilerGenerated]
	internal void set_elementTarget(VisualElement value) { }

	[CompilerGenerated]
	private void set_eventId(ulong value) { }

	protected internal void set_ignoreDisabledElements(bool value) { }

	protected void set_imguiEvent(Event value) { }

	private void set_imguiEventIsValid(bool value) { }

	private void set_isImmediatePropagationStopped(bool value) { }

	private void set_isPropagationStopped(bool value) { }

	[CompilerGenerated]
	private void set_lifeCycleStatus(LifeCycleStatus value) { }

	[CompilerGenerated]
	private void set_originalMousePosition(Vector2 value) { }

	protected void set_pooled(bool value) { }

	private void set_processed(bool value) { }

	internal void set_processedByFocusController(bool value) { }

	internal void set_propagateToIMGUI(bool value) { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal void set_propagation(EventPropagation value) { }

	[CompilerGenerated]
	internal void set_propagationPhase(PropagationPhase value) { }

	public void set_target(IEventHandler value) { }

	[CompilerGenerated]
	private void set_timestamp(long value) { }

	protected void set_tricklesDown(bool value) { }

	[CompilerGenerated]
	private void set_triggerEventId(ulong value) { }

	internal void SetTriggerEventId(ulong id) { }

	public void StopImmediatePropagation() { }

	public void StopPropagation() { }

}

