namespace System.Runtime.Serialization;

public class InvalidDataContractException : Exception
{

	public InvalidDataContractException() { }

	public InvalidDataContractException(string message) { }

	protected InvalidDataContractException(SerializationInfo info, StreamingContext context) { }

}

