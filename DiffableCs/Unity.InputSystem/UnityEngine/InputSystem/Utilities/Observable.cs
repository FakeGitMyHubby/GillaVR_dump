namespace UnityEngine.InputSystem.Utilities;

[Extension]
public static class Observable
{
	private class ForDevice : Action<T>
	{
		private IObserver<InputEventPtr> m_Observer; //Field offset: 0x10
		private InputDevice m_Device; //Field offset: 0x18
		private Type m_DeviceType; //Field offset: 0x20

		public ForDevice(Type deviceType, InputDevice device, IObserver<InputEventPtr> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(InputEventPtr value) { }

	}


	[Extension]
	public static IDisposable Call(IObservable<TValue> source, Action<TValue> action) { }

	[Extension]
	public static IDisposable CallOnce(IObservable<TValue> source, Action<TValue> action) { }

	[Extension]
	public static IObservable<InputEventPtr> ForDevice(IObservable<InputEventPtr> source, InputDevice device) { }

	[Extension]
	public static IObservable<InputEventPtr> ForDevice(IObservable<InputEventPtr> source) { }

	[Extension]
	public static IObservable<TResult> Select(IObservable<TSource> source, Func<TSource, TResult> filter) { }

	[Extension]
	public static IObservable<TResult> SelectMany(IObservable<TSource> source, Func<TSource, IEnumerable<TResult>> filter) { }

	[Extension]
	public static IObservable<TValue> Take(IObservable<TValue> source, int count) { }

	[Extension]
	public static IObservable<TValue> Where(IObservable<TValue> source, Func<TValue, bool> predicate) { }

}

