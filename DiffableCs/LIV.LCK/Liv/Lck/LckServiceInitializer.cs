namespace Liv.Lck;

[DefaultExecutionOrder(-900)]
public class LckServiceInitializer : MonoBehaviour
{
	[CompilerGenerated]
	private struct <SetEchoEnabledAsync>d__94 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckService <>4__this; //Field offset: 0x20
		public bool enabled; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeReference]
	private LckQualityConfig _qualityConfig; //Field offset: 0x20

	public LckServiceInitializer() { }

	private void Awake() { }

	public static void ConfigureServices(LckDiContainer container, ILckQualityConfig qualityConfig, Action<LckDiContainer> overrides = null) { }

}

