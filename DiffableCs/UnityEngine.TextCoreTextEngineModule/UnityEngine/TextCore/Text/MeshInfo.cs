namespace UnityEngine.TextCore.Text;

internal struct MeshInfo
{
	public int vertexCount; //Field offset: 0x0
	public TextCoreVertex[] vertexData; //Field offset: 0x8
	public Material material; //Field offset: 0x10
	public int vertexBufferSize; //Field offset: 0x18
	public bool applySDF; //Field offset: 0x1C
	internal GlyphRenderMode glyphRenderMode; //Field offset: 0x20

	public MeshInfo(int size, bool isIMGUI) { }

	internal void Clear(bool uploadChanges) { }

	internal void ClearUnusedVertices() { }

	internal void ResizeMeshInfo(int size, bool isIMGUI) { }

}

