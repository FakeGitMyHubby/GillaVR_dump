namespace Newtonsoft.Json.Linq.JsonPath;

internal class ArrayIndexFilter : PathFilter
{
	private class JValueDynamicProxy
	{

		public JValueDynamicProxy() { }

		public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result) { }

		public override bool TryConvert(JValue instance, ConvertBinder binder, out object result) { }

	}

	private Nullable<int> <Index>k__BackingField; //Field offset: 0x10

	public Nullable<int> Index
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ArrayIndexFilter() { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

	public Nullable<int> get_Index() { }

	public void set_Index(Nullable<int> value) { }

}

