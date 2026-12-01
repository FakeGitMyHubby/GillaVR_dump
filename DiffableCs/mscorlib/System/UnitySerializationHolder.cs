namespace System;

internal class UnitySerializationHolder : IComparer<U>, T
{
	private Type[] m_instantiation; //Field offset: 0x10
	private int[] m_elementTypes; //Field offset: 0x18
	private int m_genericParameterPosition; //Field offset: 0x20
	private Type m_declaringType; //Field offset: 0x28
	private MethodBase m_declaringMethod; //Field offset: 0x30
	private string m_data; //Field offset: 0x38
	private string m_assemblyName; //Field offset: 0x40
	private int m_unityType; //Field offset: 0x48

	internal UnitySerializationHolder(SerializationInfo info, StreamingContext context) { }

	internal static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type) { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual object GetRealObject(StreamingContext context) { }

	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType) { }

	internal static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type) { }

	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly) { }

	internal Type MakeElementTypes(Type type) { }

	private void ThrowInsufficientInformation(string field) { }

}

