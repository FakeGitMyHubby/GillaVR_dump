namespace UnityEngine.XR.OpenXR.NativeTypes;

public interface ISpatialCapabilityConfiguration
{

	public XrSpatialCapabilityEXT capability
	{
		 get { } //Length: 0
	}

	public uint enabledComponentCount
	{
		 get { } //Length: 0
	}

	public XrSpatialComponentTypeEXT* enabledComponents
	{
		 get { } //Length: 0
	}

	public void* next
	{
		 get { } //Length: 0
	}

	public XrStructureType type
	{
		 get { } //Length: 0
	}

	public XrSpatialCapabilityEXT get_capability() { }

	public uint get_enabledComponentCount() { }

	public XrSpatialComponentTypeEXT* get_enabledComponents() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

}

