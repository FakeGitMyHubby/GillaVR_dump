//Type is in global namespace

public class GillaProximityDoor : MonoBehaviour
{
	public class Place
	{
		public string name; //Field offset: 0x10
		[Tooltip("Where you are when you're in it (world).")]
		public Bounds area; //Field offset: 0x18
		[Tooltip("What's switched on and off with it.")]
		public GameObject[] roots; //Field offset: 0x30
		[Tooltip("The place that's out with it (BE THE MONSTER's lobby and its map), or -1.")]
		public int with; //Field offset: 0x38

		public Place() { }

	}

	private const float WallWide = null; //Field offset: 0x0
	private const float BlockAbove = null; //Field offset: 0x0
	private const float BlockBelow = null; //Field offset: 0x0
	private const float BlockFrom = null; //Field offset: 0x0
	private const float VentAbove = null; //Field offset: 0x0
	private const float VentBelow = null; //Field offset: 0x0
	public static Func<bool> YouModerate; //Field offset: 0x0
	private const float VentSide = null; //Field offset: 0x0
	private const float VentTo = null; //Field offset: 0x0
	private const float VentFrom = null; //Field offset: 0x0
	private const float WallThick = null; //Field offset: 0x0
	private const float WallTall = null; //Field offset: 0x0
	private const float WallIn = null; //Field offset: 0x0
	[Tooltip("Degrees it swings open about its up, from shut (positive: into the room the user's door faces).")]
	public float openAngle; //Field offset: 0x20
	[Tooltip("The doorway's middle, in the space of what the leaf hangs from (so it holds wherever the map's put): whoever's this near it opens it.")]
	public Vector3 middle; //Field offset: 0x24
	[Tooltip("Metres from the doorway's middle that open it.")]
	public float reach; //Field offset: 0x30
	[Tooltip("Roughly how many seconds it takes to swing open (it goes a touch past and settles); shutting takes about twice that.")]
	public float openTime; //Field offset: 0x34
	[Tooltip("Only Gilla's moderators open it from the front (ModMenuAccess.IsModerator; another player by the Moderator item in their public list).")]
	public bool moderatorsOnly; //Field offset: 0x38
	[Tooltip("The side it opens into, in its parent's space: whoever's on the other side opens it, moderator or not.")]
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

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public BoxCollider get_StaffOnlyWall() { }

	public bool InStaffRoom(Vector3 at) { }

	private void KeepOut() { }

	private bool Near() { }

	private void Start() { }

	private void Update() { }

}

