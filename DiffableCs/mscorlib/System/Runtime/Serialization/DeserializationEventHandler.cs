namespace System.Runtime.Serialization;

internal delegate DeserializationEventHandler
{

	public DeserializationEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender) { }

}

