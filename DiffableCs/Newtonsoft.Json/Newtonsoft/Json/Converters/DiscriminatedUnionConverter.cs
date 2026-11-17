namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
public class DiscriminatedUnionConverter : JsonConverter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public int tag; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <WriteJson>b__0(UnionCase c) { }

	}

	[CompilerGenerated]
	private sealed class <ExecuteFilter>d__2 : Data<EasingFunction>, T, DefaultComparer<T>, T, DefaultComparer<T>
	{
		private int <>1__state; //Field offset: 0x10
		private JToken <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<JToken> current; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<JToken> <>3__current; //Field offset: 0x30
		[Nullable(0)]
		public ScanMultipleFilter <>4__this; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x40
		[Nullable(0)]
		private JToken <c>5__3; //Field offset: 0x48
		[Nullable(0)]
		private JToken <value>5__4; //Field offset: 0x50
		[Nullable(0)]
		private JProperty <property>5__5; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<string> <>7__wrap5; //Field offset: 0x60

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

	[Nullable(0)]
	internal class Union
	{
		public readonly FSharpFunction TagReader; //Field offset: 0x10
		public readonly List<UnionCase> Cases; //Field offset: 0x18

		public Union(FSharpFunction tagReader, List<UnionCase> cases) { }

	}

	[Nullable(0)]
	internal class UnionCase
	{
		public readonly int Tag; //Field offset: 0x10
		public readonly string Name; //Field offset: 0x18
		public readonly PropertyInfo[] Fields; //Field offset: 0x20
		public readonly FSharpFunction FieldReader; //Field offset: 0x28
		public readonly FSharpFunction Constructor; //Field offset: 0x30

		public UnionCase(int tag, string name, PropertyInfo[] fields, FSharpFunction fieldReader, FSharpFunction constructor) { }

	}

	private const string CasePropertyName = null; //Field offset: 0x0
	private const string FieldsPropertyName = null; //Field offset: 0x0
	private static readonly ThreadSafeStore<Type, Union> UnionCache; //Field offset: 0x0
	private static readonly ThreadSafeStore<Type, Type> UnionTypeLookupCache; //Field offset: 0x8

	private static DiscriminatedUnionConverter() { }

	public DiscriminatedUnionConverter() { }

	public override bool CanConvert(Type objectType) { }

	private static Union CreateUnion(Type t) { }

	private static Type CreateUnionTypeLookup(Type t) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

