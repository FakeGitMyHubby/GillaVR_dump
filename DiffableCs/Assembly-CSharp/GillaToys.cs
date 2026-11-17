//Type is in global namespace

[DefaultExecutionOrder(160)]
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

		[CompilerGenerated]
		private void <QueueTask>b__11_0(object _) { }

		private void Drain() { }

		public override int get_MaximumConcurrencyLevel() { }

		protected override IEnumerable<Task> GetScheduledTasks() { }

		protected override void QueueTask(Task task) { }

		protected override bool TryDequeue(Task task) { }

		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	}

	private static GillaToys you; //Field offset: 0x0
	private Player gt; //Field offset: 0x20
	private byte shown; //Field offset: 0x28
	private CosmeticToy toy; //Field offset: 0x30
	private Transform spine; //Field offset: 0x38
	private Quaternion rest; //Field offset: 0x40
	private int hand; //Field offset: 0x50
	private int layer; //Field offset: 0x54
	private bool away; //Field offset: 0x58
	private float home; //Field offset: 0x5C
	private float pop; //Field offset: 0x60
	private float hop; //Field offset: 0x64
	private Vector3 fromPos; //Field offset: 0x68
	private Vector3 hopFrom; //Field offset: 0x74
	private Quaternion fromRot; //Field offset: 0x80
	private SkinnedMeshRenderer body; //Field offset: 0x90

	public static int Held
	{
		 get { } //Length: 160
	}

	public static byte NetState
	{
		 get { } //Length: 256
	}

	public static CosmeticToy Toy
	{
		 get { } //Length: 160
	}

	public GillaToys() { }

	[CompilerGenerated]
	private bool <KeepMonkey>g__Gone|28_0(int h) { }

	public static void AttachToPlayer() { }

	private void Awake() { }

	public static void Back() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	private void FindBody() { }

	public static int get_Held() { }

	public static byte get_NetState() { }

	public static CosmeticToy get_Toy() { }

	private void GoHome(bool popIn) { }

	private Transform HandPose(int h) { }

	public static bool HeldIn(int h) { }

	private void HopTo(int h, Vector3 at) { }

	private bool KeepMonkey() { }

	private void LateUpdate() { }

	private void Make(byte id) { }

	private void OnDestroy() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	public static void Release(int h, Vector3 velocity) { }

	public static bool TryTake(int h, Vector3 at) { }

}

