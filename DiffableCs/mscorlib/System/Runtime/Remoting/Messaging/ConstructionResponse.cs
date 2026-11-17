namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
public class ConstructionResponse : MethodResponse, TStyleProfiler, T, TTraversal, T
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

