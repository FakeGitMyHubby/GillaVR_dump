namespace UnityEngine.UIElements;

public sealed class VectorImage : ScriptableObject
{
	internal int version; //Field offset: 0x18
	internal Texture2D atlas; //Field offset: 0x20
	internal VectorImageVertex[] vertices; //Field offset: 0x28
	internal ushort[] indices; //Field offset: 0x30
	internal GradientSettings[] settings; //Field offset: 0x38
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

