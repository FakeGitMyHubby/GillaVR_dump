namespace System.Runtime.Serialization;

public sealed class SafeSerializationEventArgs : EventArgs
{
	private StreamingContext m_streamingContext; //Field offset: 0x10
	private List<object> m_serializedStates; //Field offset: 0x20

	internal IList<object> SerializedStates
	{
		 get { } //Length: 8
	}

	internal SafeSerializationEventArgs(StreamingContext streamingContext) { }

	internal IList<object> get_SerializedStates() { }

}

