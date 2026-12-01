namespace Newtonsoft.Json.Linq.JsonPath;

internal class ScanMultipleFilter : PathFilter
{
	private sealed class <ExecuteFilter>d__2 : Lazy<PlatformDetectionCache>, T, LckResult<T>, T, LckResult<T>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IEnumerable<JToken> current; //Field offset: 0x28
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		public ScanFilter <>4__this; //Field offset: 0x38
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x40
		private JToken <c>5__3; //Field offset: 0x48
		private JToken <value>5__4; //Field offset: 0x50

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

		private bool MoveNext() { }

		private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private List<string> _names; //Field offset: 0x10

	public ScanMultipleFilter(List<string> names) { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

}

