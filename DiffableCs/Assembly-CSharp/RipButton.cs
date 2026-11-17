//Type is in global namespace

public class RipButton : MonoBehaviour
{
	[CompilerGenerated]
	private struct <Leave>d__180 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkRunner r; //Field offset: 0x20
		public string what; //Field offset: 0x28
		private Task <done>5__2; //Field offset: 0x30
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public Action action; //Field offset: 0x20
	public DismemberGroup group; //Field offset: 0x28
	public Transform[] hands; //Field offset: 0x30
	public float radius; //Field offset: 0x38
	private float cooldown; //Field offset: 0x3C
	private Vector3 baseScale; //Field offset: 0x40

	public RipButton() { }

	public void Click() { }

	private void Press() { }

	private void Start() { }

	private void Update() { }

}

