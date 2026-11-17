namespace UnityEngine.UI;

[EditorBrowsable(1)]
[Obsolete("Use IMeshModifier instead", True)]
public interface IVertexModifier
{

	[EditorBrowsable(1)]
	[Obsolete("use IMeshModifier.ModifyMesh (VertexHelper verts)  instead", True)]
	public void ModifyVertices(List<UIVertex> verts) { }

}

