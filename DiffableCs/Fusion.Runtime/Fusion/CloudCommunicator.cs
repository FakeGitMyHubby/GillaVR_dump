namespace Fusion;

internal class CloudCommunicator : CommunicatorBase, T, Action<GetPlayerTradesResponse>
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private RealtimeClient <Client>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <WasExtracted>k__BackingField; //Field offset: 0x40
	private readonly byte[] _buffer; //Field offset: 0x48

	public RealtimeClient Client
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int CommunicatorID
	{
		 get { } //Length: 40
	}

	public bool WasExtracted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CloudCommunicator(RealtimeClient realtimeClient = null, FusionAppSettings appSettings = null) { }

	protected override void ConvertData(object data, out byte[] dataBuffer, out int maxLength) { }

	public void Dispose() { }

	[CompilerGenerated]
	public RealtimeClient get_Client() { }

	public override int get_CommunicatorID() { }

	[CompilerGenerated]
	public bool get_WasExtracted() { }

	public void OnEvent(EventData evt) { }

	public void Reset() { }

	public override bool SendPackage(byte code, int targetActor, bool reliable, byte* buffer, int bufferLength) { }

	public override void Service() { }

	[CompilerGenerated]
	private void set_Client(RealtimeClient value) { }

	[CompilerGenerated]
	public void set_WasExtracted(bool value) { }

}

