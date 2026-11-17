namespace SouthPointe.Serialization.MessagePack;

public class TypeHandlers
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private readonly SerializationContext context; //Field offset: 0x10
	private readonly Dictionary<Type, ITypeHandler> handlers; //Field offset: 0x18
	private readonly Dictionary<sbyte, IExtTypeHandler> extHandlers; //Field offset: 0x20
	private readonly Dictionary<Type, MapDefinition> mapDefinitions; //Field offset: 0x28

	public TypeHandlers(SerializationContext context) { }

	private void AddIfNotExist(Type type) { }

	private void AddIfNotExist(Type type, ITypeHandler handler) { }

	public ITypeHandler Get() { }

	public ITypeHandler Get(Type type) { }

	public IExtTypeHandler GetExt(sbyte extType) { }

	private Lazy<MapDefinition> GetLazyMapDefinition(Type type) { }

	public void SetHandler(Type type, ITypeHandler handler) { }

}

