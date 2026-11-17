namespace UnityEngine.UIElements;

internal class EventCallbackRegistry
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.cctor>b__15_0() { }

	}

	private static readonly EventCallbackListPool s_ListPool; //Field offset: 0x0
	internal DynamicCallbackList m_TrickleDownCallbacks; //Field offset: 0x10
	internal DynamicCallbackList m_BubbleUpCallbacks; //Field offset: 0x38

	private static EventCallbackRegistry() { }

	public EventCallbackRegistry() { }

	public void Clear() { }

	private static EventCallbackList GetCallbackList(EventCallbackList initializer = null) { }

	private DynamicCallbackList GetDynamicCallbackList(CallbackOptions callbackOptions) { }

	public void RegisterCallback(EventCallback<TEventType> callback, CallbackOptions callbackOptions = null) { }

	public void RegisterCallback(EventCallback<TEventType, TCallbackArgs> callback, TCallbackArgs userArgs, CallbackOptions callbackOptions = null) { }

	private static void ReleaseCallbackList(EventCallbackList toRelease) { }

	public bool UnregisterCallback(EventCallback<TEventType> callback, CallbackOptions callbackOptions = null) { }

	public bool UnregisterCallback(EventCallback<TEventType, TCallbackArgs> callback, CallbackOptions callbackOptions = null) { }

}

