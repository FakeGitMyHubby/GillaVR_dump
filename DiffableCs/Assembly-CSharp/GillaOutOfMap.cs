//Type is in global namespace

public class GillaOutOfMap : MonoBehaviour
{
	private sealed class <>c__DisplayClass53_0
	{
		public Vector3 pop; //Field offset: 0x10
		public bool wait; //Field offset: 0x1C

		public <>c__DisplayClass53_0() { }

		internal void <DropOne>b__0(NetworkRunner r, NetworkObject o) { }

	}

	public struct Reading
	{
		public int backs; //Field offset: 0x0
		public int fronts; //Field offset: 0x4
		public int open; //Field offset: 0x8
		public bool solid; //Field offset: 0xC

		public bool Out
		{
			 get { } //Length: 52
		}

		public bool get_Out() { }

		public override string ToString() { }

	}

	private static readonly Vector3[] Ways; //Field offset: 0x0
	private static readonly Collider[] touching; //Field offset: 0x8
	private static int <PutBacks>k__BackingField; //Field offset: 0x10
	private static Reading <Last>k__BackingField; //Field offset: 0x14
	public static bool CheckInTests; //Field offset: 0x24
	private Player gt; //Field offset: 0x20
	private Transform head; //Field offset: 0x28
	private float nextLook; //Field offset: 0x30
	private float nextKeep; //Field offset: 0x34
	private float outSince; //Field offset: 0x38
	private readonly Spot[] kept; //Field offset: 0x40
	private int keptNext; //Field offset: 0x48
	private int keptCount; //Field offset: 0x4C

	public static Reading Last
	{
		 get { } //Length: 92
		private set { } //Length: 108
	}

	public static int PutBacks
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	private static GillaOutOfMap() { }

	public GillaOutOfMap() { }

	private static void Attach() { }

	private static void Boot() { }

	private void DropAfter(float after) { }

	private static void Forget() { }

	public static Reading get_Last() { }

	public static int get_PutBacks() { }

	private void Keep(Vector3 eyes, int mask) { }

	private static Vector3[] MakeWays() { }

	public static int Mask(Player player) { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void Put(Vector3 eyes, Vector3 facing) { }

	private void PutBack(Vector3 eyes, Reading why, int mask) { }

	public static Reading Read(Vector3 eyes, int mask) { }

	private static void set_Last(Reading value) { }

	private static void set_PutBacks(int value) { }

	private void Show() { }

	private void Start() { }

	private void Update() { }

	private bool Watching() { }

}

