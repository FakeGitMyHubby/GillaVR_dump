namespace System.Runtime.Serialization;

internal sealed class SafeSerializationManager : T, IDictionary<string, StyleComplexSelector>
{
	private IList<object> m_serializedStates; //Field offset: 0x10
	private SerializationInfo m_savedSerializationInfo; //Field offset: 0x18
	private object m_realObject; //Field offset: 0x20
	private RuntimeType m_realType; //Field offset: 0x28
	private EventHandler<SafeSerializationEventArgs> SerializeObjectState; //Field offset: 0x30

	internal bool IsActive
	{
		 get { } //Length: 16
	}

	internal SafeSerializationManager() { }

	private SafeSerializationManager(SerializationInfo info, StreamingContext context) { }

	internal void CompleteDeserialization(object deserializedObject) { }

	internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context) { }

	internal bool get_IsActive() { }

	private void OnDeserialized(StreamingContext context) { }

	private object System.Runtime.Serialization.IObjectReference.GetRealObject(StreamingContext context) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

