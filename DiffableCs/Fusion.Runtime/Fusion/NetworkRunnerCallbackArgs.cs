namespace Fusion;

public static class NetworkRunnerCallbackArgs
{
	public struct Awaiter : T
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public Action continuation; //Field offset: 0x10
			public SendOrPostCallback <>9__1; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <OnCompleted>b__1(object _) { }

		}

		public struct SerializableSimulationBehaviourMeta
		{
			public SerializableType<SimulationBehaviour> Type; //Field offset: 0x0
			public int ExecutionOrder; //Field offset: 0x8

		}

		private NetworkSpawnOp _op; //Field offset: 0x0

		public bool IsCompleted
		{
			[IsReadOnly]
			 get { } //Length: 160
		}

		public Awaiter(in NetworkSpawnOp op) { }

		[IsReadOnly]
		public bool get_IsCompleted() { }

		public NetworkObject GetResult() { }

		public void OnCompleted(Action continuation) { }

	}


}

