namespace UnityEngine.UIElements;

internal class EventCallbackFunctor`2 : EventCallbackFunctorBase
{
	private EventCallback<TEventType, TCallbackArgs> m_Callback; //Field offset: 0x0
	[CompilerGenerated]
	private TCallbackArgs <userArgs>k__BackingField; //Field offset: 0x0

	internal TCallbackArgs userArgs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EventCallbackFunctor`2() { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal TCallbackArgs get_userArgs() { }

	public static EventCallbackFunctor<TEventType, TCallbackArgs> GetPooled(long eventTypeId, EventCallback<TEventType, TCallbackArgs> callback, TCallbackArgs userArgs, CallbackOptions callbackOptions = null) { }

	public override void Invoke(EventBase evt) { }

	public override bool IsEquivalentTo(long eventTypeId, Delegate callback) { }

	[CompilerGenerated]
	internal void set_userArgs(TCallbackArgs value) { }

	public override void UnregisterCallback(CallbackEventHandler target, TrickleDown useTrickleDown) { }

}

