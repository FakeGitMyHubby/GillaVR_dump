//Type is in global namespace

public class GillaProximityDoor : MonoBehaviour
{
	private struct Snap
	{
		public int tick; //Field offset: 0x0
		public Vector3 pos; //Field offset: 0x4
		public Quaternion rot; //Field offset: 0x10
		public int key; //Field offset: 0x20
		public bool cut; //Field offset: 0x24

	}

	public static Func<bool> YouModerate; //Field offset: 0x0
	public float openAngle; //Field offset: 0x20
	public Vector3 middle; //Field offset: 0x24
	public float reach; //Field offset: 0x30
	public float openTime; //Field offset: 0x34
	public bool moderatorsOnly; //Field offset: 0x38
	public Vector3 openSide; //Field offset: 0x3C
	private Quaternion shut; //Field offset: 0x48
	private float open; //Field offset: 0x58
	private float speed; //Field offset: 0x5C
	private float nextLook; //Field offset: 0x60
	private bool someoneNear; //Field offset: 0x64
	private BoxCollider wall; //Field offset: 0x68
	private BoxCollider room; //Field offset: 0x70
	private Bounds block; //Field offset: 0x78
	private bool hasBlock; //Field offset: 0x90

	public BoxCollider StaffOnlyWall
	{
		 get { } //Length: 8
	}

	private static GillaProximityDoor() { }

	public GillaProximityDoor() { }

	private void Awake() { }

	private bool Beyond(Vector3 at) { }

	private static void Forget() { }

	public BoxCollider get_StaffOnlyWall() { }

	public bool InStaffRoom(Vector3 at) { }

	private void KeepOut() { }

	private bool Near() { }

	private void Start() { }

	private void Update() { }

}

