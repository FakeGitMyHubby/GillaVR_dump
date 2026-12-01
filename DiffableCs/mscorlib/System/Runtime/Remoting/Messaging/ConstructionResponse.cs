namespace System.Runtime.Remoting.Messaging;

public class ConstructionResponse : MethodResponse, IDictionary<T, D>, T, IDictionary<TValue, TDictionary>, T
{

	public override IDictionary Properties
	{
		 get { } //Length: 4
	}

	internal ConstructionResponse(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	internal ConstructionResponse(Exception e, IMethodCallMessage msg) { }

	internal ConstructionResponse(SerializationInfo info, StreamingContext context) { }

	public override IDictionary get_Properties() { }

}

