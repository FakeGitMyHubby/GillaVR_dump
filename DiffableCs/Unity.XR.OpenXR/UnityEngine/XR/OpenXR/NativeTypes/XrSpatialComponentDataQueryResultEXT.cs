namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentDataQueryResultEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <entityIdCapacityInput>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <entityIdCountOutput>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private ulong* <entityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <entityStateCapacityInput>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private uint <entityStateCountOutput>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private XrSpatialEntityTrackingStateEXT* <entityStates>k__BackingField; //Field offset: 0x28

	public static XrSpatialComponentDataQueryResultEXT defaultValue
	{
		 get { } //Length: 40
	}

	public uint entityIdCapacityInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint entityIdCountOutput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong* entityIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint entityStateCapacityInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint entityStateCountOutput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrSpatialEntityTrackingStateEXT* entityStates
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public void* next
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public XrSpatialComponentDataQueryResultEXT(void* next) { }

	public XrSpatialComponentDataQueryResultEXT(uint entityIdCapacityInput, uint entityIdCountOutput, ulong* entityIds, uint entityStateCapacityInput, uint entityStateCountOutput, XrSpatialEntityTrackingStateEXT* entityStates) { }

	public XrSpatialComponentDataQueryResultEXT(void* next, uint entityIdCapacityInput, uint entityIdCountOutput, ulong* entityIds, uint entityStateCapacityInput, uint entityStateCountOutput, XrSpatialEntityTrackingStateEXT* entityStates) { }

	public static XrSpatialComponentDataQueryResultEXT get_defaultValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_entityIdCapacityInput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_entityIdCountOutput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong* get_entityIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_entityStateCapacityInput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_entityStateCountOutput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrSpatialEntityTrackingStateEXT* get_entityStates() { }

	[CompilerGenerated]
	[IsReadOnly]
	public void* get_next() { }

	[CompilerGenerated]
	[IsReadOnly]
	public XrStructureType get_type() { }

	[CompilerGenerated]
	public void set_entityIdCapacityInput(uint value) { }

	[CompilerGenerated]
	public void set_entityIdCountOutput(uint value) { }

	[CompilerGenerated]
	public void set_entityIds(ulong* value) { }

	[CompilerGenerated]
	public void set_entityStateCapacityInput(uint value) { }

	[CompilerGenerated]
	public void set_entityStateCountOutput(uint value) { }

	[CompilerGenerated]
	public void set_entityStates(XrSpatialEntityTrackingStateEXT* value) { }

	[CompilerGenerated]
	public void set_next(void* value) { }

	public void SetEntityIds(NativeArray<ulong> ids) { }

	public void SetEntityStates(NativeArray<XrSpatialEntityTrackingStateEXT> states) { }

}

