//Type is in global namespace

public class SoulGhost : MonoBehaviour
{
	private const float Out = null; //Field offset: 0x0
	private const float Hang = null; //Field offset: 0x0
	private const float Back = null; //Field offset: 0x0
	private static readonly int Alpha; //Field offset: 0x0
	private Vector3 from; //Field offset: 0x20
	private Vector3 to; //Field offset: 0x2C
	private float t; //Field offset: 0x38
	private readonly List<Mesh> meshes; //Field offset: 0x40
	private readonly List<Renderer> parts; //Field offset: 0x48
	private MaterialPropertyBlock block; //Field offset: 0x50
	private SoulScythe scythe; //Field offset: 0x58
	private bool snapped; //Field offset: 0x60

	private static SoulGhost() { }

	public SoulGhost() { }

	private void OnDestroy() { }

	public static void Spawn(List<SkinnedMeshRenderer> body, Vector3 toward, SoulScythe scythe) { }

	private void Update() { }

}

