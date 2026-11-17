//Type is in global namespace

public class FallRespawn : MonoBehaviour
{
	private const int NotFloors = null; //Field offset: 0x0
	[Tooltip("How far under the lowest floor (m) your head may fall before you're put back.")]
	public float fallBelow; //Field offset: 0x20
	private Player gt; //Field offset: 0x28
	private Transform head; //Field offset: 0x30
	private float killY; //Field offset: 0x38
	private float tall; //Field offset: 0x3C
	private Vector3 spawnFeet; //Field offset: 0x40
	private Vector3 spawnFacing; //Field offset: 0x4C

	public FallRespawn() { }

	private static void Attach() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void Put(Vector3 eyes) { }

	private void Start() { }

	private void Update() { }

}

