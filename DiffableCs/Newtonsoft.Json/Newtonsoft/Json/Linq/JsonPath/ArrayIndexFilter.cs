namespace Newtonsoft.Json.Linq.JsonPath;

internal class ArrayIndexFilter : PathFilter
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[NullableContext(1)]
	private class JValueDynamicProxy
	{

		public JValueDynamicProxy() { }

		public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result) { }

		public override bool TryConvert(JValue instance, ConvertBinder binder, out object result) { }

	}

	[CompilerGenerated]
	private Nullable<int> <Index>k__BackingField; //Field offset: 0x10

	public Nullable<int> Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ArrayIndexFilter() { }

	[IteratorStateMachine(typeof(<ExecuteFilter>d__4))]
	[NullableContext(1)]
	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

	[CompilerGenerated]
	public Nullable<int> get_Index() { }

	[CompilerGenerated]
	public void set_Index(Nullable<int> value) { }

}

