namespace UnityEngine.InputSystem.Utilities;

internal class TakeNObservable`1 : Action<TResult>
{
	private class Select : T
	{
		private SelectManyObservable<TSource, TResult> m_Observable; //Field offset: 0x0
		private readonly IObserver<TResult> m_Observer; //Field offset: 0x0

		public Select(SelectManyObservable<TSource, TResult> observable, IObserver<TResult> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TSource evt) { }

	}

	private IObservable<TValue> m_Source; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0

	public TakeNObservable`1(IObservable<TValue> source, int count) { }

	public IDisposable Subscribe(IObserver<TValue> observer) { }

}

