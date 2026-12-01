namespace UnityEngine.InputSystem.Utilities;

internal class WhereObservable`1 : T
{
	private class Take : IList<JsonSchema>
	{
		private IObserver<TSource> m_Observer; //Field offset: 0x0
		private int m_Remaining; //Field offset: 0x0

		public Take(TakeNObservable<TSource> observable, IObserver<TSource> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TSource evt) { }

	}

	private readonly IObservable<TValue> m_Source; //Field offset: 0x0
	private readonly Func<TValue, bool> m_Predicate; //Field offset: 0x0

	public WhereObservable`1(IObservable<TValue> source, Func<TValue, bool> predicate) { }

	public IDisposable Subscribe(IObserver<TValue> observer) { }

}

