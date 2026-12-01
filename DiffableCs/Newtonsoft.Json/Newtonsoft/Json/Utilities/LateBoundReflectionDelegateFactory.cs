namespace Newtonsoft.Json.Utilities;

internal class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory
{
	private sealed class <>c__DisplayClass3_0
	{
		public ConstructorInfo c; //Field offset: 0x10
		public MethodBase method; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal object <CreateParameterizedConstructor>b__0(object[] a) { }

		internal object <CreateParameterizedConstructor>b__1(object[] a) { }

	}

	private sealed class <>c__DisplayClass4_0`1
	{
		public ConstructorInfo c; //Field offset: 0x0
		public MethodBase method; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal object <CreateMethodCall>b__0(T o, object[] a) { }

		internal object <CreateMethodCall>b__1(T o, object[] a) { }

	}

	private sealed class <>c__DisplayClass5_0`1
	{
		public Type type; //Field offset: 0x0
		public ConstructorInfo constructorInfo; //Field offset: 0x0

		public <>c__DisplayClass5_0`1() { }

		internal T <CreateDefaultConstructor>b__0() { }

		internal T <CreateDefaultConstructor>b__1() { }

	}

	private sealed class <>c__DisplayClass6_0`1
	{
		public PropertyInfo propertyInfo; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal object <CreateGet>b__0(T o) { }

	}

	private sealed class <>c__DisplayClass7_0`1
	{
		public FieldInfo fieldInfo; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		internal object <CreateGet>b__0(T o) { }

	}

	private sealed class <>c__DisplayClass8_0`1
	{
		public FieldInfo fieldInfo; //Field offset: 0x0

		public <>c__DisplayClass8_0`1() { }

		internal void <CreateSet>b__0(T o, object v) { }

	}

	private struct <WriteEscapedJavaScriptStringWithDelimitersAsync>d__13 : KeyValuePair<__Canon, ValueTuple<__Canon, __Canon>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public string s; //Field offset: 0x28
		public TextWriter writer; //Field offset: 0x30
		public bool[] charEscapeFlags; //Field offset: 0x38
		public StringEscapeHandling stringEscapeHandling; //Field offset: 0x40
		public JsonTextWriter client; //Field offset: 0x48
		public char[] writeBuffer; //Field offset: 0x50
		public CancellationToken cancellationToken; //Field offset: 0x58
		public char delimiter; //Field offset: 0x60
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x68

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly LateBoundReflectionDelegateFactory _instance; //Field offset: 0x0

	internal static ReflectionDelegateFactory Instance
	{
		 get { } //Length: 88
	}

	private static LateBoundReflectionDelegateFactory() { }

	public LateBoundReflectionDelegateFactory() { }

	public override Func<TValue> CreateDefaultConstructor(Type type) { }

	public override Func<T, object> CreateGet(PropertyInfo propertyInfo) { }

	public override Func<T, object> CreateGet(FieldInfo fieldInfo) { }

	public override MethodCall<TKey, object> CreateMethodCall(MethodBase method) { }

	public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method) { }

	public override Action<T, object> CreateSet(FieldInfo fieldInfo) { }

	public override Action<T, object> CreateSet(PropertyInfo propertyInfo) { }

	internal static ReflectionDelegateFactory get_Instance() { }

}

