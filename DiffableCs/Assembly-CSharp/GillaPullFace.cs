//Type is in global namespace

public class GillaPullFace : MonoBehaviour
{
	private readonly List<ValueTuple<Transform, Vector3>> shifted; //Field offset: 0x20
	private readonly Dictionary<Transform, float> follows; //Field offset: 0x28
	private SkinnedMeshRenderer skin; //Field offset: 0x30
	private Vector3[] verts; //Field offset: 0x38
	private float[] onHead; //Field offset: 0x40
	private Matrix4x4 bind; //Field offset: 0x48
	private bool looked; //Field offset: 0x88

	public GillaPullFace() { }

	private float Follows(Transform c) { }

	private static bool Kept(Transform c) { }

	private void LateUpdate() { }

	private void Look() { }

	private void OnDisable() { }

	private void Undo() { }

	private void Update() { }

}

