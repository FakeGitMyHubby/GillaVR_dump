namespace Liv.Lck;

internal class LckEventForwarder`2 : T
{
	private readonly ILckEventBus _eventBus; //Field offset: 0x0
	private readonly Func<TResult, TEvent> _selector; //Field offset: 0x0
	private readonly Action<TEvent> _forwardingAction; //Field offset: 0x0

	internal LckEventForwarder`2(ILckEventBus eventBus, Func<TResult, TEvent> selector, Action<TEvent> forwardingAction) { }

	public void Dispose() { }

	private void OnEventReceived(TResult evt) { }

}

