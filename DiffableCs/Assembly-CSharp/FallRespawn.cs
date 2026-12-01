//Type is in global namespace

public class FallRespawn : MonoBehaviour
{
	private static FallRespawn here; //Field offset: 0x0
	private static Scene belowFor; //Field offset: 0x8
	private static float below; //Field offset: 0x10
	public float fallBelow; //Field offset: 0x20
	private Player gt; //Field offset: 0x28
	private Transform head; //Field offset: 0x30
	private float killY; //Field offset: 0x38
	private float tall; //Field offset: 0x3C
	private Vector3 spawnFeet; //Field offset: 0x40
	private Vector3 spawnFacing; //Field offset: 0x4C

	public static float LostBelow
	{
		 get { } //Length: 520
	}

	private static FallRespawn() { }

	public FallRespawn() { }

	private static void Attach() { }

	private static void Boot() { }

	public static float get_LostBelow() { }

	private static float Lowest(Transform besides) { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void Put(Vector3 eyes) { }

	public static bool Spawn(out Vector3 feet, out Vector3 facing) { }

	private void Start() { }

	private void Update() { }

}

