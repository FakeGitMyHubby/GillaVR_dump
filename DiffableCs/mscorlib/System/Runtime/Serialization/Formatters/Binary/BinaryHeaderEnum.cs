namespace System.Runtime.Serialization.Formatters.Binary;

internal enum BinaryHeaderEnum : int
{
	SerializedStreamHeader = null,
	Object = null,
	ObjectWithMap = null,
	ObjectWithMapAssemId = null,
	ObjectWithMapTyped = null,
	ObjectWithMapTypedAssemId = null,
	ObjectString = null,
	Array = null,
	MemberPrimitiveTyped = null,
	MemberReference = null,
	ObjectNull = null,
	MessageEnd = null,
	Assembly = null,
	ObjectNullMultiple256 = null,
	ObjectNullMultiple = null,
	ArraySinglePrimitive = null,
	ArraySingleObject = null,
	ArraySingleString = null,
	CrossAppDomainMap = null,
	CrossAppDomainString = null,
	CrossAppDomainAssembly = null,
	MethodCall = null,
	MethodReturn = null,
}

