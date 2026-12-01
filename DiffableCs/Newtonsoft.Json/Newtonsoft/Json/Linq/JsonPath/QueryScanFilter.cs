namespace Newtonsoft.Json.Linq.JsonPath;

internal class QueryScanFilter : PathFilter
{
	private sealed class <ExecuteFilter>d__2 : Lazy<DebugDisplaySerializer>, T, Lazy<DebugManager>, T, Lazy<FieldInfo>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IEnumerable<JToken> current; //Field offset: 0x28
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		public QueryFilter <>4__this; //Field offset: 0x38
		private JToken root; //Field offset: 0x40
		public JToken <>3__root; //Field offset: 0x48
		private JsonSelectSettings settings; //Field offset: 0x50
		public JsonSelectSettings <>3__settings; //Field offset: 0x58
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x60
		private IEnumerator<JToken> <>7__wrap2; //Field offset: 0x68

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

	internal QueryExpression Expression; //Field offset: 0x10

	public QueryScanFilter(QueryExpression expression) { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

}

