namespace UnityEngine.UIElements;

public class ConverterGroup
{
	[CompilerGenerated]
	private readonly string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <displayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <description>k__BackingField; //Field offset: 0x20
	private ConversionRegistry m_Registry; //Field offset: 0x28

	internal ConversionRegistry registerRef
	{
		 get { } //Length: 8
	}

	internal ConversionRegistry registry
	{
		 get { } //Length: 12
	}

	public ConverterGroup(string id, string displayName = null, string description = null) { }

	internal ConversionRegistry get_registerRef() { }

	internal ConversionRegistry get_registry() { }

	public bool TryConvert(ref TSource source, out TDestination destination) { }

	public bool TrySetValue(ref TContainer container, in PropertyPath path, TValue value, out VisitReturnCode returnCode) { }

}

