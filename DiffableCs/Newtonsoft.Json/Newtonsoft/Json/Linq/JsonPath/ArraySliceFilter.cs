namespace Newtonsoft.Json.Linq.JsonPath;

internal class ArraySliceFilter : PathFilter
{
	[CompilerGenerated]
	private sealed class <ExecuteFilter>d__2 : T, Converter<Type, string>, T, Converter<Type, string>, T
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<JToken> current; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		[Nullable(0)]
		public ArrayMultipleIndexFilter <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private JsonSelectSettings settings; //Field offset: 0x40
		[Nullable(0)]
		public JsonSelectSettings <>3__settings; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x50
		[Nullable(0)]
		private JToken <t>5__3; //Field offset: 0x58
		[Nullable(0)]
		private Enumerator<int> <>7__wrap3; //Field offset: 0x60

		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <ExecuteFilter>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

		[DebuggerHidden]
		private JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private Nullable<int> <Start>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<int> <End>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<int> <Step>k__BackingField; //Field offset: 0x20

	public Nullable<int> End
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<int> Start
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<int> Step
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ArraySliceFilter() { }

	[IteratorStateMachine(typeof(<ExecuteFilter>d__12))]
	[NullableContext(1)]
	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

	[CompilerGenerated]
	public Nullable<int> get_End() { }

	[CompilerGenerated]
	public Nullable<int> get_Start() { }

	[CompilerGenerated]
	public Nullable<int> get_Step() { }

	private bool IsValid(int index, int stopIndex, bool positiveStep) { }

	[CompilerGenerated]
	public void set_End(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_Start(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_Step(Nullable<int> value) { }

}

