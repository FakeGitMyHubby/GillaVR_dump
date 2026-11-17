namespace System.Runtime.Serialization;

public delegate SerializationEventHandler
{

	public SerializationEventHandler(object object, nint method) { }

	public virtual void Invoke(StreamingContext context) { }

}

