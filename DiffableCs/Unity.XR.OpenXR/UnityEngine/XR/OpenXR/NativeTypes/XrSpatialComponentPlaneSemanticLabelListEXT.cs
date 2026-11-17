namespace UnityEngine.XR.OpenXR.NativeTypes;

[IsReadOnly]
public struct XrSpatialComponentPlaneSemanticLabelListEXT
{
	[CompilerGenerated]
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <semanticLabelCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly XrSpatialPlaneSemanticLabelEXT* <semanticLabels>k__BackingField; //Field offset: 0x18

	public void* next
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint semanticLabelCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialPlaneSemanticLabelEXT* semanticLabels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, uint semanticLabelCount, XrSpatialPlaneSemanticLabelEXT* semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(uint semanticLabelCount, XrSpatialPlaneSemanticLabelEXT* semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, NativeArray<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(NativeArray<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, ReadOnly<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(ReadOnly<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	[CompilerGenerated]
	public void* get_next() { }

	[CompilerGenerated]
	public uint get_semanticLabelCount() { }

	[CompilerGenerated]
	public XrSpatialPlaneSemanticLabelEXT* get_semanticLabels() { }

	[CompilerGenerated]
	public XrStructureType get_type() { }

}

