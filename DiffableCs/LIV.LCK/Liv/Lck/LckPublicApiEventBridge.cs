namespace Liv.Lck;

internal class LckPublicApiEventBridge : T
{
	private class EventSubscription`1 : IComparable<DateTimeOffset>
	{
		private readonly ILckEventBus _eventBus; //Field offset: 0x0
		private readonly Action<TEvent> _callback; //Field offset: 0x0

		public EventSubscription`1(ILckEventBus eventBus, Action<TEvent> callback) { }

		public void Dispose() { }

	}

	private readonly ILckEventBus _eventBus; //Field offset: 0x10
	private readonly List<IDisposable> _forwarders; //Field offset: 0x18

	internal LckPublicApiEventBridge(ILckEventBus eventBus) { }

	public void Dispose() { }

	public void Forward(Action<TResult> publicEventInvoker) { }

	public void Forward(Func<TEvent, TResult> selector, Action<TResult> publicEventInvoker) { }

}

