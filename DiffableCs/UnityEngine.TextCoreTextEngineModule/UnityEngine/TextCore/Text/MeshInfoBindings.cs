namespace UnityEngine.TextCore.Text;

internal struct MeshInfoBindings
{
	public TextCoreVertex[] vertexData; //Field offset: 0x0
	public Material material; //Field offset: 0x8
	public int vertexCount; //Field offset: 0x10

	internal static void DeconstructArrayElementRaw(MeshInfoBindings[] array, int index, out object vertexData, out object material, out int vertexCount) { }

}

