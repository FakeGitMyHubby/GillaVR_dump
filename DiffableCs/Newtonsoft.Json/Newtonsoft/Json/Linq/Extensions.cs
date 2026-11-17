namespace Newtonsoft.Json.Linq;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class Extensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonSchemaType, bool> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <WriteType>b__7_0(JsonSchemaType v) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JObject, IEnumerable<JProperty>> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<JProperty> <Properties>b__4_0(JObject d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__0`1
	{
		[Nullable(0)]
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, IEnumerable<JToken>> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		[NullableContext(0)]
		internal IEnumerable<JToken> <Ancestors>b__0_0(T j) { }

	}

	[CompilerGenerated]
	private sealed class <>c__1`1
	{
		[Nullable(0)]
		public static readonly <>c__1<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, IEnumerable<JToken>> <>9__1_0; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		[NullableContext(0)]
		internal IEnumerable<JToken> <AncestorsAndSelf>b__1_0(T j) { }

	}

	[CompilerGenerated]
	private sealed class <>c__13`2
	{
		[Nullable(0)]
		public static readonly <>c__13<T, U> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, IEnumerable<JToken>> <>9__13_0; //Field offset: 0x0

		private static <>c__13`2() { }

		public <>c__13`2() { }

		[NullableContext(0)]
		internal IEnumerable<JToken> <Children>b__13_0(T c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__2`1
	{
		[Nullable(0)]
		public static readonly <>c__2<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, IEnumerable<JToken>> <>9__2_0; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		[NullableContext(0)]
		internal IEnumerable<JToken> <Descendants>b__2_0(T j) { }

	}

	[CompilerGenerated]
	private sealed class <>c__3`1
	{
		[Nullable(0)]
		public static readonly <>c__3<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, IEnumerable<JToken>> <>9__3_0; //Field offset: 0x0

		private static <>c__3`1() { }

		public <>c__3`1() { }

		[NullableContext(0)]
		internal IEnumerable<JToken> <DescendantsAndSelf>b__3_0(T j) { }

	}

	[CompilerGenerated]
	private sealed class <Convert>d__14`2 : T, BaseRenderFunc<MainPassData, RasterGraphContext>, T, BasicNode<MeshHandle>, T
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(2)]
		private U <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<T> source; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<T> <>3__source; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0

		private U System.Collections.Generic.IEnumerator<U>.Current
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
		public <Convert>d__14`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<U> System.Collections.Generic.IEnumerable<U>.GetEnumerator() { }

		[DebuggerHidden]
		private U System.Collections.Generic.IEnumerator<U>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}


	[Extension]
	public static IJEnumerable<JToken> Ancestors(IEnumerable<T> source) { }

	[Extension]
	public static IJEnumerable<JToken> AncestorsAndSelf(IEnumerable<T> source) { }

	[Extension]
	public static IJEnumerable<JToken> AsJEnumerable(IEnumerable<JToken> source) { }

	[Extension]
	public static IJEnumerable<T> AsJEnumerable(IEnumerable<T> source) { }

	[Extension]
	public static IJEnumerable<JToken> Children(IEnumerable<T> source) { }

	[Extension]
	public static IEnumerable<U> Children(IEnumerable<T> source) { }

	[Extension]
	[IteratorStateMachine(typeof(<Convert>d__14`2))]
	internal static IEnumerable<U> Convert(IEnumerable<T> source) { }

	[Extension]
	[NullableContext(2)]
	internal static U Convert(T token) { }

	[Extension]
	public static IJEnumerable<JToken> Descendants(IEnumerable<T> source) { }

	[Extension]
	public static IJEnumerable<JToken> DescendantsAndSelf(IEnumerable<T> source) { }

	[Extension]
	public static IJEnumerable<JProperty> Properties(IEnumerable<JObject> source) { }

	[Extension]
	[NullableContext(2)]
	public static U Value(IEnumerable<JToken> value) { }

	[Extension]
	public static U Value(IEnumerable<T> value) { }

	[Extension]
	public static IJEnumerable<JToken> Values(IEnumerable<JToken> source, object key) { }

	[Extension]
	public static IJEnumerable<JToken> Values(IEnumerable<JToken> source) { }

	[Extension]
	public static IEnumerable<U> Values(IEnumerable<JToken> source, object key) { }

	[Extension]
	[IteratorStateMachine(typeof(<Values>d__11`2))]
	internal static IEnumerable<U> Values(IEnumerable<T> source, object key) { }

	[Extension]
	public static IEnumerable<U> Values(IEnumerable<JToken> source) { }

}

