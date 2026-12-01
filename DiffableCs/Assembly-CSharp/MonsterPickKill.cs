//Type is in global namespace

public class MonsterPickKill : MonoBehaviour
{
	private sealed class <>c__DisplayClass81_0
	{
		public PlayerRef owner; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		internal void <ForOwnerOf>b__0(NetworkRunner runner, NetworkObject o) { }

	}

	private static GillaPickaxe owners; //Field offset: 0x0
	private static GillaGoreAssets gore; //Field offset: 0x8
	private MonsterBrain brain; //Field offset: 0x20
	private Transform hand; //Field offset: 0x28
	private int stabs; //Field offset: 0x30
	private int bodyId; //Field offset: 0x34
	private bool stabDue; //Field offset: 0x38
	private bool watching; //Field offset: 0x39
	private float watchTill; //Field offset: 0x3C
	private float hungTill; //Field offset: 0x40
	private Rigidbody hung; //Field offset: 0x48
	private Vector3 hungAt; //Field offset: 0x50
	private Vector3 tipWas; //Field offset: 0x5C
	private Vector3 tipGoing; //Field offset: 0x68

	public float Floor
	{
		 get { } //Length: 40
	}

	public Vector3 HandleWay
	{
		 get { } //Length: 24
	}

	public float LetGo
	{
		 get { } //Length: 244
	}

	public bool Ready
	{
		 get { } //Length: 96
	}

	public Vector3 Tip
	{
		 get { } //Length: 116
	}

	private Vector3 Way
	{
		 get { } //Length: 336
	}

	public MonsterPickKill() { }

	private void Awake() { }

	private static void Bleed(Transform on, Vector3 at, Vector3 way, bool big) { }

	private void FixedUpdate() { }

	public float get_Floor() { }

	public Vector3 get_HandleWay() { }

	public float get_LetGo() { }

	public bool get_Ready() { }

	public Vector3 get_Tip() { }

	private Vector3 get_Way() { }

	public Vector3 Handle(float up) { }

	private void LateUpdate() { }

	private void Let(bool fling) { }

	private static GoreSection SectionOf(Transform t) { }

	private static void Sounds(bool skull, Vector3 at) { }

	public void Stab() { }

	private void StabNow() { }

	public void Started() { }

	public Held Victim(float since, out float up) { }

	private void Watch() { }

}

