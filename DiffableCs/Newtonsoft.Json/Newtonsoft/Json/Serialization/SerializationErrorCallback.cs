namespace Newtonsoft.Json.Serialization;

public delegate SerializationErrorCallback
{

	public SerializationErrorCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object o, StreamingContext context, ErrorContext errorContext, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public virtual void Invoke(object o, StreamingContext context, ErrorContext errorContext) { }

}

