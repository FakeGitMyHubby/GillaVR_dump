namespace UnityEngine.InputSystem.Utilities;

[DefaultMember("Item")]
internal struct OneOrMore`2 : Action<Action<string>>, T, Action<Action<string>>, T
{
	private class Where : T
	{
		private WhereObservable<TValue> m_Observable; //Field offset: 0x0
		private readonly IObserver<TValue> m_Observer; //Field offset: 0x0

		public Where(WhereObservable<TValue> observable, IObserver<TValue> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TValue evt) { }

	}

	private readonly bool m_IsSingle; //Field offset: 0x0
	private readonly TValue m_Single; //Field offset: 0x0
	private readonly TList m_Multiple; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 60
	}

	public TValue Item
	{
		 get { } //Length: 176
	}

	public OneOrMore`2(TValue single) { }

	public OneOrMore`2(TList multiple) { }

	public int get_Count() { }

	public TValue get_Item(int index) { }

	public IEnumerator<TValue> GetEnumerator() { }

	public static OneOrMore<TValue, TList> op_Implicit(TValue single) { }

	public static OneOrMore<TValue, TList> op_Implicit(TList multiple) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

