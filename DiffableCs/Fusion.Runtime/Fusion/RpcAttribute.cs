namespace Fusion;

public class RpcAttribute : RpcAttributeBase
{
	public const int MaxPayloadSize = null; //Field offset: 0x0
	private readonly RpcSources <Sources>k__BackingField; //Field offset: 0x10
	private readonly RpcTargets <Targets>k__BackingField; //Field offset: 0x14
	private RpcInvokeLocalMode <InvokeLocalMode>k__BackingField; //Field offset: 0x18
	private RpcChannel <Channel>k__BackingField; //Field offset: 0x1C
	private bool <TickAligned>k__BackingField; //Field offset: 0x20
	private uint <Key>k__BackingField; //Field offset: 0x24
	private RpcHostMode <HostMode>k__BackingField; //Field offset: 0x28

	public RpcChannel Channel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RpcHostMode HostMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool InvokeLocal
	{
		 get { } //Length: 16
		 set { } //Length: 32
	}

	public RpcInvokeLocalMode InvokeLocalMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint Key
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RpcSources Sources
	{
		 get { } //Length: 8
	}

	public RpcTargets Targets
	{
		 get { } //Length: 8
	}

	public bool TickAligned
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RpcAttribute() { }

	public RpcAttribute(RpcSources sources, RpcTargets targets) { }

	public RpcChannel get_Channel() { }

	public RpcHostMode get_HostMode() { }

	public bool get_InvokeLocal() { }

	public RpcInvokeLocalMode get_InvokeLocalMode() { }

	public uint get_Key() { }

	public RpcSources get_Sources() { }

	public RpcTargets get_Targets() { }

	public bool get_TickAligned() { }

	public void set_Channel(RpcChannel value) { }

	public void set_HostMode(RpcHostMode value) { }

	public void set_InvokeLocal(bool value) { }

	public void set_InvokeLocalMode(RpcInvokeLocalMode value) { }

	public void set_Key(uint value) { }

	public void set_TickAligned(bool value) { }

}

