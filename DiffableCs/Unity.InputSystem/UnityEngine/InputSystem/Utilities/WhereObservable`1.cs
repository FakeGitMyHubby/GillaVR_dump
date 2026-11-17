namespace UnityEngine.InputSystem.Utilities;

internal class WhereObservable`1 : Action<TResult>
{
	private class Take : T
	{
		private IObserver<TValue> m_Observer; //Field offset: 0x0
		private int m_Remaining; //Field offset: 0x0

		public Take(TakeNObservable<TValue> observable, IObserver<TValue> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TValue evt) { }

	}

	private readonly IObservable<TValue> m_Source; //Field offset: 0x0
	private readonly Func<TValue, bool> m_Predicate; //Field offset: 0x0

	public WhereObservable`1(IObservable<TValue> source, Func<TValue, bool> predicate) { }

	public IDisposable Subscribe(IObserver<TValue> observer) { }

}

