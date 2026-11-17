namespace Liv.Lck;

internal interface ILckEventBus
{

	public void AddListener(Action<T> listener) { }

	public void RemoveListener(Action<T> listener) { }

	public void Trigger(T eventData) { }

}

