namespace UnityEngine.UIElements;

public struct UQueryState`1 : IEnumerator<TValueEQ>, T, IEnumerator<TValue>
{
	private class ActionQueryMatcher : UQueryMatcher
	{
		private Action<T> <callBack>k__BackingField; //Field offset: 0x0

		internal Action<T> callBack
		{
			 get { } //Length: 8
		}

		public ActionQueryMatcher() { }

		internal Action<T> get_callBack() { }

		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

	}

	internal class FirstQueryMatcher : SingleQueryMatcher
	{
		public static readonly FirstQueryMatcher Instance; //Field offset: 0x0

		private static FirstQueryMatcher() { }

		public FirstQueryMatcher() { }

		public override SingleQueryMatcher CreateNew() { }

		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

	}

	private class ListQueryMatcher`1 : UQueryMatcher
	{
		private List<T> <matches>k__BackingField; //Field offset: 0x0

		public List<T> matches
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ListQueryMatcher`1() { }

		public List<T> get_matches() { }

		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		public void Reset() { }

		public void set_matches(List<T> value) { }

	}

	private static ActionQueryMatcher<T> s_Action; //Field offset: 0x0
	private static readonly ListQueryMatcher<T, T> s_List; //Field offset: 0x0
	private static readonly ListQueryMatcher<T, VisualElement> s_EnumerationList; //Field offset: 0x0
	private readonly VisualElement m_Element; //Field offset: 0x0
	internal readonly List<RuleMatcher> m_Matchers; //Field offset: 0x0

	private static UQueryState`1() { }

	internal UQueryState`1(VisualElement element, List<RuleMatcher> matchers) { }

	public bool Equals(UQueryState<T> other) { }

	public override bool Equals(object obj) { }

	public T First() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	private T Single(SingleQueryMatcher matcher) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

