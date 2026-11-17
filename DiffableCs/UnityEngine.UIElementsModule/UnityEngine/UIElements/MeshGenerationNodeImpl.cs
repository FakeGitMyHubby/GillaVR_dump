namespace UnityEngine.UIElements;

internal class MeshGenerationNodeImpl : T
{
	private GCHandle m_SelfHandle; //Field offset: 0x10
	private Entry m_ParentEntry; //Field offset: 0x18
	private EntryRecorder m_EntryRecorder; //Field offset: 0x20
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x28

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MeshGenerationNodeImpl() { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	public void DrawGradients(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices, VectorImage gradientsOwner) { }

	public void DrawMesh(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices, Texture texture = null, TextureOptions textureOptions = null) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public void GetNode(out MeshGenerationNode node) { }

	public Entry GetParentEntry() { }

	public void GetUnsafeNode(out UnsafeMeshGenerationNode node) { }

	public void Init(Entry parentEntry, EntryRecorder entryRecorder, bool safe) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

