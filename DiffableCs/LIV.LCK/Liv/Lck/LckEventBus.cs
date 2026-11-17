namespace Liv.Lck;

internal class LckEventBus : T
{
	private readonly Dictionary<Type, Delegate> _delegates; //Field offset: 0x10

	[Preserve]
	public LckEventBus() { }

	public void AddListener(Action<T> listener) { }

	public void RemoveListener(Action<T> listener) { }

	public void Trigger(T eventData) { }

}

