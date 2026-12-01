namespace Newtonsoft.Json.Linq.JsonPath;

internal class FieldMultipleFilter : PathFilter
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ExecuteFilter>b__2_0(string n) { }

	}

	private sealed class <ExecuteFilter>d__2 : Lazy<T[]>, T, Lazy<T[]>, T, Lazy<KeyValuePair<K, V>[]>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IEnumerable<JToken> current; //Field offset: 0x28
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		public FieldFilter <>4__this; //Field offset: 0x38
		private JsonSelectSettings settings; //Field offset: 0x40
		public JsonSelectSettings <>3__settings; //Field offset: 0x48
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x50
		private IEnumerator<KeyValuePair<string, JToken>> <>7__wrap2; //Field offset: 0x58

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <ExecuteFilter>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal List<string> Names; //Field offset: 0x10

	public FieldMultipleFilter(List<string> names) { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

}

