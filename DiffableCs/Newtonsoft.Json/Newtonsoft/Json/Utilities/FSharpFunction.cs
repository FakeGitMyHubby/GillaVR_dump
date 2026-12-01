namespace Newtonsoft.Json.Utilities;

internal class FSharpFunction
{
	private readonly object _instance; //Field offset: 0x10
	private readonly MethodCall<object, object> _invoker; //Field offset: 0x18

	public FSharpFunction(object instance, MethodCall<object, object> invoker) { }

	public object Invoke(object[] args) { }

}

