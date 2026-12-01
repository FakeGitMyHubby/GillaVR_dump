namespace UnityEngine.InputSystem.Utilities;

public static class Observable
{
	private class ForDevice : T
	{
		private IObserver<InputEventPtr> m_Observer; //Field offset: 0x10
		private InputDevice m_Device; //Field offset: 0x18
		private Type m_DeviceType; //Field offset: 0x20

		public ForDevice(Type deviceType, InputDevice device, IObserver<InputEventPtr> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(InputEventPtr value) { }

	}


	public static IDisposable Call(IObservable<TDevice> source, Action<TDevice> action) { }

	public static IDisposable CallOnce(IObservable<TValue> source, Action<TValue> action) { }

	public static IObservable<InputEventPtr> ForDevice(IObservable<InputEventPtr> source, InputDevice device) { }

	public static IObservable<InputEventPtr> ForDevice(IObservable<InputEventPtr> source) { }

	public static IObservable<TValue> Select(IObservable<TParameterList> source, Func<TParameterList, TValue> filter) { }

	public static IObservable<TResult> SelectMany(IObservable<TSource> source, Func<TSource, IEnumerable<TResult>> filter) { }

	public static IObservable<TSource> Take(IObservable<TSource> source, int count) { }

	public static IObservable<TValue> Where(IObservable<TValue> source, Func<TValue, bool> predicate) { }

}

