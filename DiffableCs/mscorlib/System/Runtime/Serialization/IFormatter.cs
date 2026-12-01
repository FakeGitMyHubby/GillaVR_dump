namespace System.Runtime.Serialization;

public interface IFormatter
{

	public object Deserialize(Stream serializationStream) { }

}

