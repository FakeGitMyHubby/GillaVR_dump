namespace Photon.Client;

public class NetworkSimulationSet
{
	private bool isSimulationEnabled; //Field offset: 0x10
	private int outgoingLag; //Field offset: 0x14
	private int outgoingJitter; //Field offset: 0x18
	private int outgoingLossPercentage; //Field offset: 0x1C
	private int incomingLag; //Field offset: 0x20
	private int incomingJitter; //Field offset: 0x24
	private int incomingLossPercentage; //Field offset: 0x28
	internal PeerBase peerBase; //Field offset: 0x30
	private Thread netSimThread; //Field offset: 0x38
	private readonly object netSimLock; //Field offset: 0x40
	protected internal readonly AutoResetEvent NetSimWakeEvent; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <LostPackagesOut>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <LostPackagesIn>k__BackingField; //Field offset: 0x54

	public int IncomingJitter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int IncomingLag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int IncomingLossPercentage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected internal bool IsSimulationEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 656
	}

	public int LostPackagesIn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int LostPackagesOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int OutgoingJitter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int OutgoingLag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int OutgoingLossPercentage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetworkSimulationSet() { }

	private void FlushQueuedItems() { }

	public int get_IncomingJitter() { }

	public int get_IncomingLag() { }

	public int get_IncomingLossPercentage() { }

	protected internal bool get_IsSimulationEnabled() { }

	[CompilerGenerated]
	public int get_LostPackagesIn() { }

	[CompilerGenerated]
	public int get_LostPackagesOut() { }

	public int get_OutgoingJitter() { }

	public int get_OutgoingLag() { }

	public int get_OutgoingLossPercentage() { }

	public void set_IncomingJitter(int value) { }

	public void set_IncomingLag(int value) { }

	public void set_IncomingLossPercentage(int value) { }

	protected internal void set_IsSimulationEnabled(bool value) { }

	[CompilerGenerated]
	internal void set_LostPackagesIn(int value) { }

	[CompilerGenerated]
	internal void set_LostPackagesOut(int value) { }

	public void set_OutgoingJitter(int value) { }

	public void set_OutgoingLag(int value) { }

	public void set_OutgoingLossPercentage(int value) { }

	internal bool ShouldNetSimThreadExit() { }

	public override string ToString() { }

}

