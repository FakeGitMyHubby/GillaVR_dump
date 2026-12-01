namespace UnityEngine.Rendering;

internal struct LODGroupUpdateBatch : List<SlotDefinition>
{
	public JaggedSpan<EntityId> instanceIDs; //Field offset: 0x0
	public JaggedSpan<float3> worldSpaceReferencePoints; //Field offset: 0x20
	public JaggedSpan<float> worldSpaceSizes; //Field offset: 0x40
	public JaggedSpan<InternalLODGroupSettings> lodGroupSettings; //Field offset: 0x60
	public JaggedSpan<byte> forceLODMask; //Field offset: 0x80
	public JaggedSpan<EmbeddedLODBuffer> lodBuffers; //Field offset: 0xA0
	public LODGroupComponentMask componentMask; //Field offset: 0xC0
	public LODGroupUpdateBatchMode updateMode; //Field offset: 0xC4

	public int SectionCount
	{
		 get { } //Length: 72
	}

	public int TotalLength
	{
		 get { } //Length: 60
	}

	public LODGroupUpdateBatch(LODGroupComponentMask componentMask, LODGroupUpdateBatchMode updateMode, int initialCapacity, Allocator allocator) { }

	public LODGroupUpdateBatch(in LODGroupUpdateSection section, LODGroupUpdateBatchMode updateMode, Allocator allocator) { }

	public void AddSection(in LODGroupUpdateSection section) { }

	private bool DeepValidateImpl() { }

	public void Dispose() { }

	public int get_SectionCount() { }

	public int get_TotalLength() { }

	public int GetSectionLength(int sectionIndex) { }

	public bool HasAnyComponent(LODGroupComponentMask bits) { }

	internal void Validate() { }

	private bool ValidateEmptyOrSameLayout(LODGroupComponentMask component, JaggedSpan<T> components, JaggedSpan<EntityId> instanceIDs) { }

	private void ValidateImpl() { }

	private bool ValidateRequiredComponentIsPresent(LODGroupComponentMask component) { }

}

