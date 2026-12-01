namespace Newtonsoft.Json.Linq.JsonPath;

internal class ArraySliceFilter : PathFilter
{
	private sealed class <ExecuteFilter>d__2 : LazyLoadReference<T>, T, LazyLoadReference<Object>, T, Lazy<MapDefinition>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IEnumerable<JToken> current; //Field offset: 0x28
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		public ArrayMultipleIndexFilter <>4__this; //Field offset: 0x38
		private JsonSelectSettings settings; //Field offset: 0x40
		public JsonSelectSettings <>3__settings; //Field offset: 0x48
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x50
		private JToken <t>5__3; //Field offset: 0x58
		private Enumerator<int> <>7__wrap3; //Field offset: 0x60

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

	private Nullable<int> <Start>k__BackingField; //Field offset: 0x10
	private Nullable<int> <End>k__BackingField; //Field offset: 0x18
	private Nullable<int> <Step>k__BackingField; //Field offset: 0x20

	public Nullable<int> End
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<int> Start
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<int> Step
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ArraySliceFilter() { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

	public Nullable<int> get_End() { }

	public Nullable<int> get_Start() { }

	public Nullable<int> get_Step() { }

	private bool IsValid(int index, int stopIndex, bool positiveStep) { }

	public void set_End(Nullable<int> value) { }

	public void set_Start(Nullable<int> value) { }

	public void set_Step(Nullable<int> value) { }

}

