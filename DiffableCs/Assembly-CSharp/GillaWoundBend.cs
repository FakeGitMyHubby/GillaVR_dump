//Type is in global namespace

[DefaultExecutionOrder(1000)]
public class GillaWoundBend : MonoBehaviour
{
	private static readonly int OtherBone; //Field offset: 0x0
	public Transform other; //Field offset: 0x20
	public Matrix4x4 bind; //Field offset: 0x28
	private Renderer shown; //Field offset: 0x68
	private MaterialPropertyBlock block; //Field offset: 0x70

	private static GillaWoundBend() { }

	public GillaWoundBend() { }

	public void Bend() { }

	private void LateUpdate() { }

}

