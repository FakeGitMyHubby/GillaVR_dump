namespace Liv.Lck;

public class LckServiceInitializer : MonoBehaviour
{
	private struct <SetEchoEnabledAsync>d__94 : List<Vertex>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckService <>4__this; //Field offset: 0x20
		public bool enabled; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private LckQualityConfig _qualityConfig; //Field offset: 0x20

	public LckServiceInitializer() { }

	private void Awake() { }

	public static void ConfigureServices(LckDiContainer container, ILckQualityConfig qualityConfig, Action<LckDiContainer> overrides = null) { }

}

