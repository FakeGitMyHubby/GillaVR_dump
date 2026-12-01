namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentDataQueryResultEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private void* <next>k__BackingField; //Field offset: 0x8
	private uint <entityIdCapacityInput>k__BackingField; //Field offset: 0x10
	private uint <entityIdCountOutput>k__BackingField; //Field offset: 0x14
	private ulong* <entityIds>k__BackingField; //Field offset: 0x18
	private uint <entityStateCapacityInput>k__BackingField; //Field offset: 0x20
	private uint <entityStateCountOutput>k__BackingField; //Field offset: 0x24
	private XrSpatialEntityTrackingStateEXT* <entityStates>k__BackingField; //Field offset: 0x28

	public static XrSpatialComponentDataQueryResultEXT defaultValue
	{
		 get { } //Length: 40
	}

	public uint entityIdCapacityInput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint entityIdCountOutput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong* entityIds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint entityStateCapacityInput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint entityStateCountOutput
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrSpatialEntityTrackingStateEXT* entityStates
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public void* next
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentDataQueryResultEXT(void* next) { }

	public XrSpatialComponentDataQueryResultEXT(uint entityIdCapacityInput, uint entityIdCountOutput, ulong* entityIds, uint entityStateCapacityInput, uint entityStateCountOutput, XrSpatialEntityTrackingStateEXT* entityStates) { }

	public XrSpatialComponentDataQueryResultEXT(void* next, uint entityIdCapacityInput, uint entityIdCountOutput, ulong* entityIds, uint entityStateCapacityInput, uint entityStateCountOutput, XrSpatialEntityTrackingStateEXT* entityStates) { }

	public static XrSpatialComponentDataQueryResultEXT get_defaultValue() { }

	public uint get_entityIdCapacityInput() { }

	public uint get_entityIdCountOutput() { }

	public ulong* get_entityIds() { }

	public uint get_entityStateCapacityInput() { }

	public uint get_entityStateCountOutput() { }

	public XrSpatialEntityTrackingStateEXT* get_entityStates() { }

	public void* get_next() { }

	public XrStructureType get_type() { }

	public void set_entityIdCapacityInput(uint value) { }

	public void set_entityIdCountOutput(uint value) { }

	public void set_entityIds(ulong* value) { }

	public void set_entityStateCapacityInput(uint value) { }

	public void set_entityStateCountOutput(uint value) { }

	public void set_entityStates(XrSpatialEntityTrackingStateEXT* value) { }

	public void set_next(void* value) { }

	public void SetEntityIds(NativeArray<ulong> ids) { }

	public void SetEntityStates(NativeArray<XrSpatialEntityTrackingStateEXT> states) { }

}

