//Type is in global namespace

public class GillaVoxelSplash : MonoBehaviour
{
	private const float Gravity = null; //Field offset: 0x0
	private static readonly int DotsId; //Field offset: 0x0
	private static readonly int BrightId; //Field offset: 0x4
	private static GillaVoxelSplash instance; //Field offset: 0x8
	public Mesh ball; //Field offset: 0x20
	public Mesh drop; //Field offset: 0x28
	public Material material; //Field offset: 0x30
	[Tooltip("The most of each at once.")]
	public int most; //Field offset: 0x38
	private ParticleSystem balls; //Field offset: 0x40
	private ParticleSystem drops; //Field offset: 0x48

	private static GillaVoxelSplash() { }

	public GillaVoxelSplash() { }

	private void Awake() { }

	private void Burst(ParticleSystem ps, Vector3 at, float strength, int count, float small, float big, Color colour) { }

	public static void Emit(Vector3 at, float strength) { }

	private ParticleSystem Make(string name, Mesh mesh) { }

	private void OnDestroy() { }

}

