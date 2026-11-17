//Type is in global namespace

[RequireComponent(typeof(Rigidbody))]
public class GillaItem : MonoBehaviour
{
	public static readonly List<GillaItem> All; //Field offset: 0x0
	[Tooltip("What the recycler's screen calls it.")]
	public string label; //Field offset: 0x20
	[Tooltip("The bolts the recycler pays for it (its name's from when it paid coins).")]
	public int coins; //Field offset: 0x28
	[Tooltip("Its knocks on things (louder the harder it hits).")]
	public AudioClip[] knocks; //Field offset: 0x30
	[Tooltip("It stays till it's lost, however long it lies untouched, and no recycler takes it (the keycard: GillaItemDirector).")]
	public bool keeps; //Field offset: 0x38
	[Tooltip("A recycler takes it (not a stick of dynamite: GillaDynamite).")]
	public bool recycles; //Field offset: 0x39
	[CompilerGenerated]
	private int <Hand>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private bool <Swallowed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <Gone>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private bool <Pinned>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private bool <Floats>k__BackingField; //Field offset: 0x43
	[CompilerGenerated]
	private bool <Laid>k__BackingField; //Field offset: 0x44
	private bool passes; //Field offset: 0x45
	[CompilerGenerated]
	private bool <ForMonsters>k__BackingField; //Field offset: 0x46
	[CompilerGenerated]
	private bool <StaffOnly>k__BackingField; //Field offset: 0x47
	[CompilerGenerated]
	private bool <Stuck>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <Worn>k__BackingField; //Field offset: 0x49
	public Action<Vector3, Vector3, float, Collider> Knocked; //Field offset: 0x50
	[CompilerGenerated]
	private float <KnockLoudness>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Vector3 <InHandAt>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private Quaternion <InHandTurn>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Rigidbody <Body>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Collider[] <Colliders>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private GillaItemNet <Net>k__BackingField; //Field offset: 0x88
	private Renderer[] renderers; //Field offset: 0x90
	private float bornY; //Field offset: 0x98
	private float stirred; //Field offset: 0x9C
	private float knockCool; //Field offset: 0xA0
	private bool throwWaits; //Field offset: 0xA4
	private Vector3 throwVelocity; //Field offset: 0xA8
	private Vector3 throwSpin; //Field offset: 0xB4

	public Rigidbody Body
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Collider[] Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Floats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool ForMonsters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Gone
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int Hand
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HeldByOther
	{
		 get { } //Length: 132
	}

	public bool HeldLastByMe
	{
		 get { } //Length: 132
	}

	public Vector3 InHandAt
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public Quaternion InHandTurn
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool JustKnocked
	{
		 get { } //Length: 16
	}

	public float KnockLoudness
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Laid
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Lost
	{
		 get { } //Length: 112
	}

	public bool Mine
	{
		 get { } //Length: 176
	}

	public GillaItemNet Net
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Passes
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	public bool PaysMe
	{
		 get { } //Length: 132
	}

	public bool Pinned
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool StaffOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Still
	{
		 get { } //Length: 140
	}

	public bool Stuck
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Swallowed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Worn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static GillaItem() { }

	public GillaItem() { }

	public void AuthorityChanged(bool mine) { }

	private void Awake() { }

	private void Fly(Vector3 velocity, Vector3 spin) { }

	[CompilerGenerated]
	public Rigidbody get_Body() { }

	[CompilerGenerated]
	public Collider[] get_Colliders() { }

	[CompilerGenerated]
	public bool get_Floats() { }

	[CompilerGenerated]
	public bool get_ForMonsters() { }

	[CompilerGenerated]
	public bool get_Gone() { }

	[CompilerGenerated]
	public int get_Hand() { }

	public bool get_HeldByOther() { }

	public bool get_HeldLastByMe() { }

	[CompilerGenerated]
	public Vector3 get_InHandAt() { }

	[CompilerGenerated]
	public Quaternion get_InHandTurn() { }

	public bool get_JustKnocked() { }

	[CompilerGenerated]
	public float get_KnockLoudness() { }

	[CompilerGenerated]
	public bool get_Laid() { }

	public bool get_Lost() { }

	public bool get_Mine() { }

	[CompilerGenerated]
	public GillaItemNet get_Net() { }

	public bool get_Passes() { }

	public bool get_PaysMe() { }

	[CompilerGenerated]
	public bool get_Pinned() { }

	[CompilerGenerated]
	public bool get_StaffOnly() { }

	public bool get_Still() { }

	[CompilerGenerated]
	public bool get_Stuck() { }

	[CompilerGenerated]
	public bool get_Swallowed() { }

	[CompilerGenerated]
	public bool get_Worn() { }

	public void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private void Hold() { }

	public void Hush(float seconds) { }

	public void Knock(Vector3 at, float speed) { }

	private void Lay() { }

	private void OnCollisionEnter(Collision hit) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Recycle() { }

	public void Release(Vector3 velocity, Vector3 spin) { }

	[CompilerGenerated]
	private void set_Body(Rigidbody value) { }

	[CompilerGenerated]
	private void set_Colliders(Collider[] value) { }

	[CompilerGenerated]
	public void set_Floats(bool value) { }

	[CompilerGenerated]
	public void set_ForMonsters(bool value) { }

	[CompilerGenerated]
	private void set_Gone(bool value) { }

	[CompilerGenerated]
	private void set_Hand(int value) { }

	[CompilerGenerated]
	public void set_InHandAt(Vector3 value) { }

	[CompilerGenerated]
	public void set_InHandTurn(Quaternion value) { }

	[CompilerGenerated]
	public void set_KnockLoudness(float value) { }

	[CompilerGenerated]
	public void set_Laid(bool value) { }

	[CompilerGenerated]
	private void set_Net(GillaItemNet value) { }

	public void set_Passes(bool value) { }

	[CompilerGenerated]
	public void set_Pinned(bool value) { }

	[CompilerGenerated]
	public void set_StaffOnly(bool value) { }

	[CompilerGenerated]
	public void set_Stuck(bool value) { }

	[CompilerGenerated]
	private void set_Swallowed(bool value) { }

	[CompilerGenerated]
	public void set_Worn(bool value) { }

	public void ShowGone() { }

	public void ShowSwallowed() { }

	private void Start() { }

	public void Swallow(int recycler) { }

	public void Take(int hand) { }

	private void Update() { }

}

