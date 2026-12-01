namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSpatialComponentPlaneSemanticLabelListEXT
{
	private readonly XrStructureType <type>k__BackingField; //Field offset: 0x0
	private readonly void* <next>k__BackingField; //Field offset: 0x8
	private readonly uint <semanticLabelCount>k__BackingField; //Field offset: 0x10
	private readonly XrSpatialPlaneSemanticLabelEXT* <semanticLabels>k__BackingField; //Field offset: 0x18

	public void* next
	{
		 get { } //Length: 8
	}

	public uint semanticLabelCount
	{
		 get { } //Length: 8
	}

	public XrSpatialPlaneSemanticLabelEXT* semanticLabels
	{
		 get { } //Length: 8
	}

	public XrStructureType type
	{
		 get { } //Length: 8
	}

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, uint semanticLabelCount, XrSpatialPlaneSemanticLabelEXT* semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(uint semanticLabelCount, XrSpatialPlaneSemanticLabelEXT* semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, NativeArray<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(NativeArray<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(void* next, ReadOnly<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public XrSpatialComponentPlaneSemanticLabelListEXT(ReadOnly<XrSpatialPlaneSemanticLabelEXT> semanticLabels) { }

	public void* get_next() { }

	public uint get_semanticLabelCount() { }

	public XrSpatialPlaneSemanticLabelEXT* get_semanticLabels() { }

	public XrStructureType get_type() { }

}

