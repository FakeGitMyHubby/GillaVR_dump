namespace UnityEngine.InputSystem.Utilities;

internal class SelectManyObservable`2 : Action<TResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0`1
	{
		public IDisposable subscription; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal void <CallOnce>b__0() { }

	}

	private readonly IObservable<TSource> m_Source; //Field offset: 0x0
	private readonly Func<TSource, IEnumerable<TResult>> m_Filter; //Field offset: 0x0

	public SelectManyObservable`2(IObservable<TSource> source, Func<TSource, IEnumerable<TResult>> filter) { }

	public IDisposable Subscribe(IObserver<TResult> observer) { }

}

