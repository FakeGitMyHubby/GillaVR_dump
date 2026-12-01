namespace UnityEngine.UIElements;

internal class EventCallbackFunctor`2 : EventCallbackFunctorBase
{
	private EventCallback<TCallbackArgs, TEventType> m_Callback; //Field offset: 0x0
	private TEventType <userArgs>k__BackingField; //Field offset: 0x0

	internal TEventType userArgs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EventCallbackFunctor`2() { }

	public override void Dispose() { }

	internal TEventType get_userArgs() { }

	public static EventCallbackFunctor<TCallbackArgs, TEventType> GetPooled(long eventTypeId, EventCallback<TCallbackArgs, TEventType> callback, TEventType userArgs, CallbackOptions callbackOptions = null) { }

	public override void Invoke(EventBase evt) { }

	public override bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	internal void set_userArgs(TEventType value) { }

	public override void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

