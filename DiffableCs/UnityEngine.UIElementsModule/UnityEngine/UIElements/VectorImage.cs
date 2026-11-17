namespace UnityEngine.UIElements;

[HelpURL("ui-systems/work-with-vector-graphics")]
public sealed class VectorImage : ScriptableObject
{
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule"})]
	internal int version; //Field offset: 0x18
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule", "UnityEditor.VectorGraphicsModule"})]
	internal Texture2D atlas; //Field offset: 0x20
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule", "UnityEditor.VectorGraphicsModule"})]
	internal VectorImageVertex[] vertices; //Field offset: 0x28
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule"})]
	internal ushort[] indices; //Field offset: 0x30
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule"})]
	internal GradientSettings[] settings; //Field offset: 0x38
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.VectorGraphicsModule"})]
	internal Vector2 size; //Field offset: 0x40

	public float height
	{
		 get { } //Length: 8
	}

	public float width
	{
		 get { } //Length: 8
	}

	public VectorImage() { }

	public float get_height() { }

	public float get_width() { }

	private void OnDestroy() { }

}

