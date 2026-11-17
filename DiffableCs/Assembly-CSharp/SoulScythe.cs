//Type is in global namespace

public class SoulScythe : MonoBehaviour, T2
{
	[CompilerGenerated]
	private struct <>c__DisplayClass37_0
	{
		public float radius; //Field offset: 0x0

	}

	private static SoulScythe prefab; //Field offset: 0x0
	[Tooltip("The blade, from where it meets the handle to its point.")]
	public Transform bladeBase; //Field offset: 0x20
	[Tooltip("The blade, from where it meets the handle to its point.")]
	public Transform tip; //Field offset: 0x28
	[Tooltip("The arc it leaves when swung.")]
	public TrailRenderer arc; //Field offset: 0x30
	[Tooltip("How fast (m/s) the point must move for the arc to show.")]
	public float arcSpeed; //Field offset: 0x38
	[Tooltip("How near (m) the blade must pass a player's head or body to yank their soul.")]
	public float hitRadius; //Field offset: 0x3C
	[Tooltip("Seconds between yanks, and before the same player can be yanked again.")]
	public float cooldown; //Field offset: 0x40
	[Tooltip("Seconds between yanks, and before the same player can be yanked again.")]
	public float perPlayer; //Field offset: 0x44
	[Tooltip("The soul's look (Gilla/SoulGhost).")]
	public Material ghost; //Field offset: 0x48
	public AudioClip[] swishes; //Field offset: 0x50
	public AudioClip[] yanks; //Field offset: 0x58
	public AudioClip[] snaps; //Field offset: 0x60
	private bool live; //Field offset: 0x68
	private int hand; //Field offset: 0x6C
	private Vector3 lastTip; //Field offset: 0x70
	private float speed; //Field offset: 0x7C
	private float lastSwish; //Field offset: 0x80
	private float lastYank; //Field offset: 0x84
	private bool swinging; //Field offset: 0x88
	private readonly Dictionary<int, float> yanked; //Field offset: 0x90

	public SoulScythe() { }

	public bool LetGo(Vector3 velocity) { }

	public void Live() { }

	private float Near(Vector3 p) { }

	private void OnEnable() { }

	private static SoulScythe Prefab() { }

	private void Reap() { }

	public void Taken(int h) { }

	private void Update() { }

	public static void Yank(NetworkApe by, PlayerRef target) { }

}

