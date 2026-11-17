namespace System.Runtime.Serialization;

public interface IDataContractSurrogate
{

	public Type GetDataContractType(Type type) { }

	public object GetDeserializedObject(object obj, Type targetType) { }

	public object GetObjectToSerialize(object obj, Type targetType) { }

}

