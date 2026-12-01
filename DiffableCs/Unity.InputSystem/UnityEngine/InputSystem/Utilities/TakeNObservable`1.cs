namespace UnityEngine.InputSystem.Utilities;

internal class TakeNObservable`1 : T
{
	private class Select : IList<JsonConverter>
	{
		private SelectManyObservable<TValue, TValue> m_Observable; //Field offset: 0x0
		private readonly IObserver<TValue> m_Observer; //Field offset: 0x0

		public Select(SelectManyObservable<TValue, TValue> observable, IObserver<TValue> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TValue evt) { }

	}

	private IObservable<TResult> m_Source; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0

	public TakeNObservable`1(IObservable<TResult> source, int count) { }

	public IDisposable Subscribe(IObserver<TResult> observer) { }

}

