namespace Newtonsoft.Json.Linq;

public static class Extensions
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JsonSchemaType, bool> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <WriteType>b__7_0(JsonSchemaType v) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JObject, IEnumerable<JProperty>> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<JProperty> <Properties>b__4_0(JObject d) { }

	}

	private sealed class <>c__0`1
	{
		public static readonly <>c__0<U> <>9; //Field offset: 0x0
		public static Func<U, IEnumerable<JToken>> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal IEnumerable<JToken> <Ancestors>b__0_0(U j) { }

	}

	private sealed class <>c__1`1
	{
		public static readonly <>c__1<T> <>9; //Field offset: 0x0
		public static Func<T, IEnumerable<JToken>> <>9__1_0; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		internal IEnumerable<JToken> <AncestorsAndSelf>b__1_0(T j) { }

	}

	private sealed class <>c__13`2
	{
		public static readonly <>c__13<T, T> <>9; //Field offset: 0x0
		public static Func<T, IEnumerable<JToken>> <>9__13_0; //Field offset: 0x0

		private static <>c__13`2() { }

		public <>c__13`2() { }

		internal IEnumerable<JToken> <Children>b__13_0(T c) { }

	}

	private sealed class <>c__2`1
	{
		public static readonly <>c__2<T> <>9; //Field offset: 0x0
		public static Func<T, IEnumerable<JToken>> <>9__2_0; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		internal IEnumerable<JToken> <Descendants>b__2_0(T j) { }

	}

	private sealed class <>c__3`1
	{
		public static readonly <>c__3<U> <>9; //Field offset: 0x0
		public static Func<U, IEnumerable<JToken>> <>9__3_0; //Field offset: 0x0

		private static <>c__3`1() { }

		public <>c__3`1() { }

		internal IEnumerable<JToken> <DescendantsAndSelf>b__3_0(U j) { }

	}

	private sealed class <Convert>d__14`2 : KeyValuePair<__Canon, DataSourceContext>, T, KeyValuePair<__Canon, int>, T, KeyValuePair<__Canon, Matrix4x4>
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<T> source; //Field offset: 0x0
		public IEnumerable<T> <>3__source; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<U>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Convert>d__14`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<U>.GetEnumerator() { }

		private T System.Collections.Generic.IEnumerator<U>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}


	public static IJEnumerable<JToken> Ancestors(IEnumerable<T> source) { }

	public static IJEnumerable<JToken> AncestorsAndSelf(IEnumerable<T> source) { }

	public static IJEnumerable<JToken> AsJEnumerable(IEnumerable<JToken> source) { }

	public static IJEnumerable<T> AsJEnumerable(IEnumerable<T> source) { }

	public static IJEnumerable<JToken> Children(IEnumerable<T> source) { }

	public static IEnumerable<T> Children(IEnumerable<U> source) { }

	internal static IEnumerable<U> Convert(IEnumerable<T> source) { }

	internal static U Convert(T token) { }

	public static IJEnumerable<JToken> Descendants(IEnumerable<T> source) { }

	public static IJEnumerable<JToken> DescendantsAndSelf(IEnumerable<T> source) { }

	public static IJEnumerable<JProperty> Properties(IEnumerable<JObject> source) { }

	public static U Value(IEnumerable<JToken> value) { }

	public static U Value(IEnumerable<U> value) { }

	public static IJEnumerable<JToken> Values(IEnumerable<JToken> source, object key) { }

	public static IJEnumerable<JToken> Values(IEnumerable<JToken> source) { }

	public static IEnumerable<T> Values(IEnumerable<JToken> source, object key) { }

	internal static IEnumerable<U> Values(IEnumerable<T> source, object key) { }

	public static IEnumerable<T> Values(IEnumerable<JToken> source) { }

}

