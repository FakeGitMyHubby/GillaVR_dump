//Type is in global namespace

public class SoulScythe : MonoBehaviour, T
{
	private struct <>c__DisplayClass62_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public Vector3 chest; //Field offset: 0x8

	}

	private static SoulScythe prefab; //Field offset: 0x0
	public Transform bladeBase; //Field offset: 0x20
	public Transform tip; //Field offset: 0x28
	public TrailRenderer arc; //Field offset: 0x30
	public float arcSpeed; //Field offset: 0x38
	public float hitRadius; //Field offset: 0x3C
	public float cooldown; //Field offset: 0x40
	public float perPlayer; //Field offset: 0x44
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

