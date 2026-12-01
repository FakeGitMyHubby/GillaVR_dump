namespace UnityEngine.UIElements;

public class ConverterGroup
{
	private readonly string <id>k__BackingField; //Field offset: 0x10
	private readonly string <displayName>k__BackingField; //Field offset: 0x18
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

	public bool TryConvert(ref TContainer source, out TValue destination) { }

	public bool TrySetValue(ref TSource container, in PropertyPath path, TDestination value, out VisitReturnCode returnCode) { }

}

