//Type is in global namespace

public class GillaSawHits : MonoBehaviour
{
	private sealed class <>c__DisplayClass79_0
	{
		public GillaSandboxShredder <>4__this; //Field offset: 0x10
		public AudioClip[] crunch; //Field offset: 0x18
		public bool wood; //Field offset: 0x20
		public float side; //Field offset: 0x24
		public Material look; //Field offset: 0x28
		public AudioClip[] clatter; //Field offset: 0x30

		public <>c__DisplayClass79_0() { }

		internal void <TakeProp>b__0() { }

	}

	private class Cut
	{
		public NetworkApe ape; //Field offset: 0x10
		public GillaDummy dummy; //Field offset: 0x18
		public GillaCorpse body; //Field offset: 0x20
		public GillaWounds wounds; //Field offset: 0x28
		public GoreSection section; //Field offset: 0x30
		public int slot; //Field offset: 0x34
		public Along along; //Field offset: 0x38
		public Vector3 entry; //Field offset: 0x60
		public Vector3 way; //Field offset: 0x6C
		public string bone; //Field offset: 0x78
		public float units; //Field offset: 0x80
		public float halfLength; //Field offset: 0x84
		public float through; //Field offset: 0x88
		public float depth; //Field offset: 0x8C
		public float touched; //Field offset: 0x90
		public bool done; //Field offset: 0x94

		public Cut() { }

		public bool Same(NetworkApe a, GillaDummy d, GillaCorpse b, GoreSection s) { }

	}

	private class Foreseen
	{
		public GillaWounds w; //Field offset: 0x10
		public Along along; //Field offset: 0x18
		public List<Mesh> meshes; //Field offset: 0x40
		public CancellationTokenSource drop; //Field offset: 0x48
		public float at; //Field offset: 0x50
		public float seen; //Field offset: 0x54

		public Foreseen() { }

	}

	private struct Plane
	{
		public string bone; //Field offset: 0x0
		public Vector3 entry; //Field offset: 0x8
		public Vector3 way; //Field offset: 0x14
		public float units; //Field offset: 0x20
		public float stretch; //Field offset: 0x24
		public Along along; //Field offset: 0x28

	}

	private static readonly Vector3 HeadMiddle; //Field offset: 0x0
	public RobotSaw saw; //Field offset: 0x20
	private string <Sawing>k__BackingField; //Field offset: 0x28
	private float <Through>k__BackingField; //Field offset: 0x30
	private int <Bites>k__BackingField; //Field offset: 0x34
	private int <Throughs>k__BackingField; //Field offset: 0x38
	private GoreSection <LastThroughSection>k__BackingField; //Field offset: 0x3C
	private Along <LastThrough>k__BackingField; //Field offset: 0x40
	private Vector3 <BiteAt>k__BackingField; //Field offset: 0x68
	private Vector3 <BiteNormal>k__BackingField; //Field offset: 0x74
	private Vector3 <BiteWay>k__BackingField; //Field offset: 0x80
	private Transform sprocket; //Field offset: 0x90
	private Transform nose; //Field offset: 0x98
	private Transform[] links; //Field offset: 0xA0
	private readonly List<ValueTuple<GoreSection, Vector3, Vector3, float>> shapes; //Field offset: 0xA8
	private readonly List<Cut> cuts; //Field offset: 0xB0
	private readonly HashSet<ValueTuple<Object, GoreSection>> outFirst; //Field offset: 0xB8
	private readonly HashSet<ValueTuple<Object, GoreSection>> inPart; //Field offset: 0xC0
	private float sprayIn; //Field offset: 0xC8
	private float bitsIn; //Field offset: 0xCC
	private readonly Dictionary<Object, float> killed; //Field offset: 0xD0
	private readonly Dictionary<int, float> killedOwners; //Field offset: 0xD8
	private readonly Dictionary<ValueTuple<Object, GoreSection>, Foreseen> foreseen; //Field offset: 0xE0
	private int <Foresaw>k__BackingField; //Field offset: 0xE8
	private int <UsedForeseen>k__BackingField; //Field offset: 0xEC
	private string <LastForeseeMiss>k__BackingField; //Field offset: 0xF0
	private Vector3 lastBack; //Field offset: 0xF8
	private Vector3 lastTip; //Field offset: 0x104
	private bool hadBar; //Field offset: 0x110
	private int <Slices>k__BackingField; //Field offset: 0x114
	private readonly Dictionary<PieceKey, float> inPiece; //Field offset: 0x118
	private readonly List<ValueTuple<GillaPieceId, Vector3>> touching; //Field offset: 0x120
	private readonly List<PieceKey> stillIn; //Field offset: 0x128
	private readonly HashSet<PieceKey> touchingNow; //Field offset: 0x130
	private readonly HashSet<PieceKey> waiting; //Field offset: 0x138

	public Vector3 BiteAt
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	public Vector3 BiteNormal
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	public int Bites
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector3 BiteWay
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	public int Foresaw
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string LastForeseeMiss
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Along LastThrough
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	public GoreSection LastThroughSection
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string Sawing
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Slices
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float Through
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Throughs
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int UsedForeseen
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaSawHits() { }

	public GillaSawHits() { }

	private bool <Pieces>b__103_0(PieceKey k) { }

	internal static Vector3 Across(Vector3 normal, Vector3 axis, float most) { }

	public bool Bar(out Vector3 back, out Vector3 tip, out Vector3 normal, out float half) { }

	private Cut Begin(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb) { }

	private static float Closest(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1, out Vector3 onA, out Vector3 onB) { }

	private static bool Done(Foreseen f) { }

	private void Drop(ValueTuple<Object, GoreSection> key, Foreseen f) { }

	private void DropForeseen(bool all) { }

	private Cut Find(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GoreSection section) { }

	private void Foresee(Object who, GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb) { }

	private void Forget() { }

	public Vector3 get_BiteAt() { }

	public Vector3 get_BiteNormal() { }

	public int get_Bites() { }

	public Vector3 get_BiteWay() { }

	public int get_Foresaw() { }

	public string get_LastForeseeMiss() { }

	public Along get_LastThrough() { }

	public GoreSection get_LastThroughSection() { }

	public string get_Sawing() { }

	public int get_Slices() { }

	public float get_Through() { }

	public int get_Throughs() { }

	public int get_UsedForeseen() { }

	private void LateUpdate() { }

	private static float Moved(Along a, Along b) { }

	private static bool Near(Along a, Along b) { }

	private void Pieces(Vector3 back, Vector3 tip, Vector3 normal, float half, float dt) { }

	private bool PlaneOf(GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb, out Plane p) { }

	private void Saw(Cut c, float dt, Vector3 at, Vector3 onBar, Vector3 barWay, float half) { }

	private void Send(Cut c) { }

	private void SendThrough(Cut c) { }

	private void set_BiteAt(Vector3 value) { }

	private void set_BiteNormal(Vector3 value) { }

	private void set_Bites(int value) { }

	private void set_BiteWay(Vector3 value) { }

	private void set_Foresaw(int value) { }

	private void set_LastForeseeMiss(string value) { }

	private void set_LastThrough(Along value) { }

	private void set_LastThroughSection(GoreSection value) { }

	private void set_Sawing(string value) { }

	private void set_Slices(int value) { }

	private void set_Through(float value) { }

	private void set_Throughs(int value) { }

	private void set_UsedForeseen(int value) { }

	private void Spray(Cut c, Vector3 at, Vector3 onBar, Vector3 barWay, float dt) { }

	private void Start() { }

	private static float Turned(Along a, Along b) { }

	public bool Waiting(PieceKey key) { }

}

