namespace UnityEngine.UIElements;

internal class EventCallbackFunctor`1 : EventCallbackFunctorBase
{
	private EventCallback<TEventType> m_Callback; //Field offset: 0x0

	public EventCallbackFunctor`1() { }

	public override void Dispose() { }

	public static EventCallbackFunctor<TEventType> GetPooled(long eventTypeId, EventCallback<TEventType> callback, CallbackOptions callbackOptions = null) { }

	public override void Invoke(EventBase evt) { }

	public override bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	public override void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

