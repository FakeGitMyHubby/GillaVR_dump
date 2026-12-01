namespace Fusion.Sockets.V2;

internal struct Channel
{
	public byte Id; //Field offset: 0x0
	public ChannelFlags Flags; //Field offset: 0x1
	public uint NotifyGroup; //Field offset: 0x4
	public List NotifyQueue; //Field offset: 0x8
	public List SendQueue; //Field offset: 0x18
	public List ResendQueue; //Field offset: 0x28
	public uint SendGroup; //Field offset: 0x38
	public uint RecvGroup; //Field offset: 0x3C
	public List RecvQueue; //Field offset: 0x40

	public int MtuData
	{
		 get { } //Length: 8
	}

	public bool Reliable
	{
		 get { } //Length: 12
	}

	public bool CheckFlag(ChannelFlags flag) { }

	public int get_MtuData() { }

	public bool get_Reliable() { }

	public override string ToString() { }

}

