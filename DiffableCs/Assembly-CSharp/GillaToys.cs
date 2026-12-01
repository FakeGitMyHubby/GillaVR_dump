//Type is in global namespace

public class GillaToys : MonoBehaviour
{
	private sealed class Limited : TaskScheduler
	{
		internal readonly LinkedList<Task> queue; //Field offset: 0x18
		private readonly int most; //Field offset: 0x20
		private int draining; //Field offset: 0x24
		internal int busy; //Field offset: 0x28
		internal int done; //Field offset: 0x2C
		internal int mostWaiting; //Field offset: 0x30
		internal double ms; //Field offset: 0x38
		internal double longest; //Field offset: 0x40

		public override int MaximumConcurrencyLevel
		{
			 get { } //Length: 8
		}

		public Limited(int most) { }

		private void <QueueTask>b__11_0(object _) { }

		private void Drain() { }

		public override int get_MaximumConcurrencyLevel() { }

		protected override IEnumerable<Task> GetScheduledTasks() { }

		protected override void QueueTask(Task task) { }

		protected override bool TryDequeue(Task task) { }

		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	}

	private static GillaToys you; //Field offset: 0x0
	public static bool TestTwirl; //Field offset: 0x8
	private Player gt; //Field offset: 0x20
	private byte shown; //Field offset: 0x28
	private CosmeticToy toy; //Field offset: 0x30
	private GillaHotDog dog; //Field offset: 0x38
	private Transform spine; //Field offset: 0x40
	private Transform forearm; //Field offset: 0x48
	private Quaternion rest; //Field offset: 0x50
	private int hand; //Field offset: 0x60
	private int layer; //Field offset: 0x64
	private bool away; //Field offset: 0x68
	private bool covered; //Field offset: 0x69
	private float home; //Field offset: 0x6C
	private float pop; //Field offset: 0x70
	private float hop; //Field offset: 0x74
	private Vector3 fromPos; //Field offset: 0x78
	private Vector3 hopFrom; //Field offset: 0x84
	private Quaternion fromRot; //Field offset: 0x90
	private SkinnedMeshRenderer body; //Field offset: 0xA0
	private HandPoser[] posers; //Field offset: 0xA8
	private int fisted; //Field offset: 0xB0
	private int twirled; //Field offset: 0xB4
	private int twirlHand; //Field offset: 0xB8
	private float curled; //Field offset: 0xBC

	public static int Fisted
	{
		 get { } //Length: 160
	}

	public static int Held
	{
		 get { } //Length: 160
	}

	private Transform Home
	{
		 get { } //Length: 140
	}

	public static byte NetState
	{
		 get { } //Length: 404
	}

	public static CosmeticToy Toy
	{
		 get { } //Length: 160
	}

	public static int Twirled
	{
		 get { } //Length: 160
	}

	public GillaToys() { }

	private bool <KeepMonkey>g__Gone|44_0(int h) { }

	public static void AttachToPlayer() { }

	private void Awake() { }

	public static void Back() { }

	private static void Boot() { }

	private void FindBody() { }

	public static int get_Fisted() { }

	public static int get_Held() { }

	private Transform get_Home() { }

	public static byte get_NetState() { }

	public static CosmeticToy get_Toy() { }

	public static int get_Twirled() { }

	private void GoHome(bool popIn) { }

	private Transform HandPose(int h) { }

	private void Hands(int fist, int twirl) { }

	public static bool HeldIn(int h) { }

	private void HopTo(int h, Vector3 at) { }

	private bool InSchool() { }

	private bool KeepMonkey() { }

	private bool KeepOnArm() { }

	private void LateUpdate() { }

	private void Make(byte id) { }

	private static XRNode NodeOf(int h) { }

	private void OnDestroy() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private int Pose() { }

	public static void Release(int h, Vector3 velocity) { }

	public static bool TryTake(int h, Vector3 at) { }

}

