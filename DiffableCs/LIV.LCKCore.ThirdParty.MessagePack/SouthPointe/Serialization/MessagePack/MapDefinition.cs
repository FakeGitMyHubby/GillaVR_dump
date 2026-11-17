namespace SouthPointe.Serialization.MessagePack;

public class MapDefinition
{
	private const BindingFlags MethodFlags = null; //Field offset: 0x0
	private static readonly Type[] serializableUnityTypes; //Field offset: 0x0
	private static readonly Type[] callbackTypes; //Field offset: 0x8
	public readonly Type Type; //Field offset: 0x10
	public readonly Dictionary<string, FieldInfo> FieldInfos; //Field offset: 0x18
	public readonly Dictionary<string, ITypeHandler> FieldHandlers; //Field offset: 0x20
	public readonly Dictionary<Type, MethodInfo[]> Callbacks; //Field offset: 0x28

	private static MapDefinition() { }

	internal MapDefinition(SerializationContext context, Type type) { }

	private bool AttributesExist(MemberInfo info, Type attributeType) { }

	private bool IsFieldSerializable(SerializationContext context, FieldInfo info) { }

	private bool IsSerializable(SerializationContext context, Type type) { }

}

