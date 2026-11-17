namespace Liv.Lck;

internal class LckEventForwarder`2 : IComparable<decimal>
{
	private readonly ILckEventBus _eventBus; //Field offset: 0x0
	private readonly Func<TEvent, TResult> _selector; //Field offset: 0x0
	private readonly Action<TResult> _forwardingAction; //Field offset: 0x0

	internal LckEventForwarder`2(ILckEventBus eventBus, Func<TEvent, TResult> selector, Action<TResult> forwardingAction) { }

	public void Dispose() { }

	private void OnEventReceived(TEvent evt) { }

}

