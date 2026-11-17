namespace System.Runtime.Serialization;

internal static class DataContractSurrogateCaller
{

	internal static Type GetDataContractType(IDataContractSurrogate surrogate, Type type) { }

	internal static object GetDeserializedObject(IDataContractSurrogate surrogate, object obj, Type objType, Type memberType) { }

	internal static object GetObjectToSerialize(IDataContractSurrogate surrogate, object obj, Type objType, Type membertype) { }

}

