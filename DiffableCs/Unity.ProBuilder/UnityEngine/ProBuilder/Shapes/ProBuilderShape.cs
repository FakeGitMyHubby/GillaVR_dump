namespace UnityEngine.ProBuilder.Shapes;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
internal sealed class ProBuilderShape : MonoBehaviour
{
	private const string k_HelpUrl = null; //Field offset: 0x0
	private const string k_IconPath = null; //Field offset: 0x0
	private const float k_MinHeight = null; //Field offset: 0x0
	[SerializeReference]
	private Shape m_Shape; //Field offset: 0x20
	[SerializeField]
	private Quaternion m_ShapeRotation; //Field offset: 0x28
	private ProBuilderMesh m_Mesh; //Field offset: 0x38
	[SerializeField]
	internal ushort m_UnmodifiedMeshVersion; //Field offset: 0x40
	[SerializeField]
	private Vector3 m_Size; //Field offset: 0x44
	private Bounds m_EditionBounds; //Field offset: 0x50
	[SerializeField]
	private Vector3 m_LocalCenter; //Field offset: 0x68

	public Bounds editionBounds
	{
		 get { } //Length: 108
	}

	public bool isEditable
	{
		 get { } //Length: 40
	}

	public ProBuilderMesh mesh
	{
		 get { } //Length: 272
	}

	public Shape shape
	{
		 get { } //Length: 8
	}

	public Bounds shapeLocalBounds
	{
		 get { } //Length: 56
	}

	public Quaternion shapeRotation
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Bounds shapeWorldBounds
	{
		 get { } //Length: 80
	}

	public Vector3 shapeWorldCenter
	{
		 get { } //Length: 44
	}

	public Vector3 size
	{
		 get { } //Length: 12
		 set { } //Length: 188
	}

	public ProBuilderShape() { }

	public Bounds get_editionBounds() { }

	public bool get_isEditable() { }

	public ProBuilderMesh get_mesh() { }

	public Shape get_shape() { }

	public Bounds get_shapeLocalBounds() { }

	public Quaternion get_shapeRotation() { }

	public Bounds get_shapeWorldBounds() { }

	public Vector3 get_shapeWorldCenter() { }

	public Vector3 get_size() { }

	private void OnValidate() { }

	internal void Rebuild(Vector3 pivotPosition, Quaternion rotation, Bounds bounds) { }

	internal void Rebuild(Bounds bounds, Quaternion rotation) { }

	private void Rebuild() { }

	internal void RotateInsideBounds(Quaternion deltaRotation) { }

	public void set_shapeRotation(Quaternion value) { }

	public void set_size(Vector3 value) { }

	internal void SetShape(Shape shape) { }

	internal void UpdateBounds(Bounds bounds) { }

	internal void UpdateShape() { }

}

