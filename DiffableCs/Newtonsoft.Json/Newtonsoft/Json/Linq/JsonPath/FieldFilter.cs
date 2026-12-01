namespace Newtonsoft.Json.Linq.JsonPath;

internal class FieldFilter : PathFilter
{
	private sealed class <ExecuteFilter>d__12 : T, Lazy<MapDefinition>, T, Lazy<HashSet<TextElement>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ArraySliceFilter <>4__this; //Field offset: 0x28
		private IEnumerable<JToken> current; //Field offset: 0x30
		public IEnumerable<JToken> <>3__current; //Field offset: 0x38
		private JsonSelectSettings settings; //Field offset: 0x40
		public JsonSelectSettings <>3__settings; //Field offset: 0x48
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x50
		private JArray <a>5__3; //Field offset: 0x58
		private int <stepCount>5__4; //Field offset: 0x60
		private int <stopIndex>5__5; //Field offset: 0x64
		private bool <positiveStep>5__6; //Field offset: 0x68
		private int <i>5__7; //Field offset: 0x6C

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <ExecuteFilter>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal string Name; //Field offset: 0x10

	public FieldFilter(string name) { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

}

