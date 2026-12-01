//Type is in global namespace

public class GillaItem : MonoBehaviour
{
	public static readonly List<GillaItem> All; //Field offset: 0x0
	public string label; //Field offset: 0x20
	public int coins; //Field offset: 0x28
	public AudioClip[] knocks; //Field offset: 0x30
	public bool keeps; //Field offset: 0x38
	public bool recycles; //Field offset: 0x39
	private int <Hand>k__BackingField; //Field offset: 0x3C
	private bool <Swallowed>k__BackingField; //Field offset: 0x40
	private bool <Gone>k__BackingField; //Field offset: 0x41
	private bool <Pinned>k__BackingField; //Field offset: 0x42
	private bool <Floats>k__BackingField; //Field offset: 0x43
	private bool <Laid>k__BackingField; //Field offset: 0x44
	private bool <Parked>k__BackingField; //Field offset: 0x45
	private bool passes; //Field offset: 0x46
	private bool <ForMonsters>k__BackingField; //Field offset: 0x47
	private bool <StaffOnly>k__BackingField; //Field offset: 0x48
	private bool <Stuck>k__BackingField; //Field offset: 0x49
	private bool <Worn>k__BackingField; //Field offset: 0x4A
	private bool <Bound>k__BackingField; //Field offset: 0x4B
	private Transform <Follow>k__BackingField; //Field offset: 0x50
	public Action<Vector3, Vector3, float, Collider> Knocked; //Field offset: 0x58
	private float <KnockLoudness>k__BackingField; //Field offset: 0x60
	private Vector3 <InHandAt>k__BackingField; //Field offset: 0x64
	private Quaternion <InHandTurn>k__BackingField; //Field offset: 0x70
	private Rigidbody <Body>k__BackingField; //Field offset: 0x80
	private Collider[] <Colliders>k__BackingField; //Field offset: 0x88
	private GillaItemNet <Net>k__BackingField; //Field offset: 0x90
	private Renderer[] renderers; //Field offset: 0x98
	private readonly List<Renderer> hidden; //Field offset: 0xA0
	private float stirred; //Field offset: 0xA8
	private float knockCool; //Field offset: 0xAC
	private bool throwWaits; //Field offset: 0xB0
	private Vector3 throwVelocity; //Field offset: 0xB4
	private Vector3 throwSpin; //Field offset: 0xC0

	public Rigidbody Body
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Bound
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Collider[] Colliders
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Floats
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Transform Follow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ForMonsters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Gone
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Hand
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool HeldByOther
	{
		 get { } //Length: 136
	}

	public bool HeldLastByMe
	{
		 get { } //Length: 136
	}

	public bool InAStash
	{
		 get { } //Length: 136
	}

	public Vector3 InHandAt
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Quaternion InHandTurn
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public bool JustKnocked
	{
		 get { } //Length: 16
	}

	public float KnockLoudness
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Laid
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Lost
	{
		 get { } //Length: 184
	}

	public bool Mine
	{
		 get { } //Length: 180
	}

	public GillaItemNet Net
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Parked
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Passes
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	public bool PaysMe
	{
		 get { } //Length: 136
	}

	public bool Pinned
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool StaffOnly
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Still
	{
		 get { } //Length: 140
	}

	public bool Stuck
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Swallowed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool ThrowWaits
	{
		 get { } //Length: 8
	}

	public bool Worn
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static GillaItem() { }

	public GillaItem() { }

	public void AuthorityChanged(bool mine) { }

	private void Awake() { }

	private void Fly(Vector3 velocity, Vector3 spin) { }

	public Rigidbody get_Body() { }

	public bool get_Bound() { }

	public Collider[] get_Colliders() { }

	public bool get_Floats() { }

	public Transform get_Follow() { }

	public bool get_ForMonsters() { }

	public bool get_Gone() { }

	public int get_Hand() { }

	public bool get_HeldByOther() { }

	public bool get_HeldLastByMe() { }

	public bool get_InAStash() { }

	public Vector3 get_InHandAt() { }

	public Quaternion get_InHandTurn() { }

	public bool get_JustKnocked() { }

	public float get_KnockLoudness() { }

	public bool get_Laid() { }

	public bool get_Lost() { }

	public bool get_Mine() { }

	public GillaItemNet get_Net() { }

	public bool get_Parked() { }

	public bool get_Passes() { }

	public bool get_PaysMe() { }

	public bool get_Pinned() { }

	public bool get_StaffOnly() { }

	public bool get_Still() { }

	public bool get_Stuck() { }

	public bool get_Swallowed() { }

	public bool get_ThrowWaits() { }

	public bool get_Worn() { }

	public void GoneHere() { }

	public void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private void Hide() { }

	private void Hold() { }

	public void Hush(float seconds) { }

	public void Knock(Vector3 at, float speed) { }

	private void Lay() { }

	public void NotHanded() { }

	private void OnCollisionEnter(Collision hit) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Park(bool on) { }

	public void Recycle() { }

	public void Release(Vector3 velocity, Vector3 spin) { }

	private void set_Body(Rigidbody value) { }

	public void set_Bound(bool value) { }

	private void set_Colliders(Collider[] value) { }

	public void set_Floats(bool value) { }

	public void set_Follow(Transform value) { }

	public void set_ForMonsters(bool value) { }

	private void set_Gone(bool value) { }

	private void set_Hand(int value) { }

	public void set_InHandAt(Vector3 value) { }

	public void set_InHandTurn(Quaternion value) { }

	public void set_KnockLoudness(float value) { }

	public void set_Laid(bool value) { }

	private void set_Net(GillaItemNet value) { }

	private void set_Parked(bool value) { }

	public void set_Passes(bool value) { }

	public void set_Pinned(bool value) { }

	public void set_StaffOnly(bool value) { }

	public void set_Stuck(bool value) { }

	private void set_Swallowed(bool value) { }

	public void set_Worn(bool value) { }

	public void ShowGone() { }

	public void ShowSwallowed() { }

	private void Start() { }

	public void Stashed() { }

	public void Swallow(int recycler) { }

	public void Take(int hand) { }

	public void Unstashed() { }

	private void Update() { }

}

