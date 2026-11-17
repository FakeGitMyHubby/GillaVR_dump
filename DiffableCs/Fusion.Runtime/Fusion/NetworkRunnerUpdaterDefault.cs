namespace Fusion;

public sealed class NetworkRunnerUpdaterDefault : Action<UnlinkNintendoSwitchDeviceIdResult>
{
	[CompilerGenerated]
	private static class <>O
	{
		public static UpdateFunction <0>__InvokeUpdate; //Field offset: 0x0
		public static UpdateFunction <1>__InvokeRender; //Field offset: 0x8

	}

	public struct NetworkRunnerRender
	{

	}

	public struct NetworkRunnerUpdate
	{

	}

	private class PlayerLoopSystemRegistration : T
	{
		public class ConnectRequest
		{
			[CompilerGenerated]
			[DebuggerBrowsable(0)]
			private NetAddress <RemoteAddress>k__BackingField; //Field offset: 0x10
			internal Nullable<OnConnectionRequestReply> Result; //Field offset: 0x28

			public NetAddress RemoteAddress
			{
				[CompilerGenerated]
				 get { } //Length: 20
				[CompilerGenerated]
				 set { } //Length: 20
			}

			public ConnectRequest() { }

			public void Accept() { }

			[CompilerGenerated]
			public NetAddress get_RemoteAddress() { }

			public void Refuse() { }

			[CompilerGenerated]
			public void set_RemoteAddress(NetAddress value) { }

			public void Waiting() { }

		}

		public NetworkRunnerUpdaterDefaultInvokeSettings UpdateSettings; //Field offset: 0x10
		public NetworkRunnerUpdaterDefaultInvokeSettings RenderSettings; //Field offset: 0x20

		public PlayerLoopSystemRegistration(NetworkRunnerUpdaterDefaultInvokeSettings updateSettings, NetworkRunnerUpdaterDefaultInvokeSettings renderSettings) { }

		public void Dispose() { }

	}

	private static List<NetworkRunner> _instances; //Field offset: 0x0
	private static int _instanceCount; //Field offset: 0x8
	private static PlayerLoopSystemRegistration _registration; //Field offset: 0x10
	public NetworkRunnerUpdaterDefaultInvokeSettings UpdateSettings; //Field offset: 0x10
	public NetworkRunnerUpdaterDefaultInvokeSettings RenderSettings; //Field offset: 0x20

	private static NetworkRunnerUpdaterDefault() { }

	public NetworkRunnerUpdaterDefault() { }

	[RuntimeInitializeOnLoadMethod]
	private static void ClearStatics() { }

	private void Fusion.INetworkRunnerUpdater.Initialize(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerUpdater.Shutdown(NetworkRunner runner) { }

	private static void InvokeRender() { }

	private static void InvokeUpdate() { }

	public static bool RegisterInPlayerLoop(NetworkRunnerUpdaterDefaultInvokeSettings updateSettings, NetworkRunnerUpdaterDefaultInvokeSettings renderSettings) { }

	public static bool UnregisterFromPlayerLoop() { }

}

