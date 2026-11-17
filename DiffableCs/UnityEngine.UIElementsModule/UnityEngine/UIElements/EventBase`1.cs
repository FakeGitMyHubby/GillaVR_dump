namespace UnityEngine.UIElements;

[EventCategory(0)]
public abstract class EventBase`1 : EventBase
{
	[Flags]
	private enum LifeCycleStatus : int
	{
		None = null,
		PropagationStopped = null,
		ImmediatePropagationStopped = null,
		Dispatching = null,
		Pooled = null,
		IMGUIEventIsValid = null,
		PropagateToIMGUI = null,
		Dispatched = null,
		Processed = null,
		ProcessedByFocusController = null,
	}

	private static readonly long s_TypeId; //Field offset: 0x0
	private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0
	internal static readonly EventCategory EventCategory; //Field offset: 0x0
	private int m_RefCount; //Field offset: 0x0

	public override long eventTypeId
	{
		 get { } //Length: 60
	}

	private static EventBase`1() { }

	protected EventBase`1() { }

	internal override void Acquire() { }

	public sealed override void Dispose() { }

	public override long get_eventTypeId() { }

	public static T GetPooled() { }

	internal static T GetPooled(EventBase e) { }

	protected override void Init() { }

	private static void ReleasePooled(T evt) { }

	protected internal static void SetCreateFunction(Func<T> createMethod) { }

	public static long TypeId() { }

}

