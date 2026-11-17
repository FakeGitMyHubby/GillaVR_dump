namespace Fusion;

[AttributeUsage(64, Inherited = False, AllowMultiple = False)]
public class RpcAttribute : RpcAttributeBase
{
	public const int MaxPayloadSize = null; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly RpcSources <Sources>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly RpcTargets <Targets>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private RpcInvokeLocalMode <InvokeLocalMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private RpcChannel <Channel>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <TickAligned>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private uint <Key>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private RpcHostMode <HostMode>k__BackingField; //Field offset: 0x28

	public RpcChannel Channel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RpcHostMode HostMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool InvokeLocal
	{
		 get { } //Length: 16
		 set { } //Length: 32
	}

	public RpcInvokeLocalMode InvokeLocalMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RpcSources Sources
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RpcTargets Targets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool TickAligned
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RpcAttribute() { }

	public RpcAttribute(RpcSources sources, RpcTargets targets) { }

	[CompilerGenerated]
	public RpcChannel get_Channel() { }

	[CompilerGenerated]
	public RpcHostMode get_HostMode() { }

	public bool get_InvokeLocal() { }

	[CompilerGenerated]
	public RpcInvokeLocalMode get_InvokeLocalMode() { }

	[CompilerGenerated]
	public uint get_Key() { }

	[CompilerGenerated]
	public RpcSources get_Sources() { }

	[CompilerGenerated]
	public RpcTargets get_Targets() { }

	[CompilerGenerated]
	public bool get_TickAligned() { }

	[CompilerGenerated]
	public void set_Channel(RpcChannel value) { }

	[CompilerGenerated]
	public void set_HostMode(RpcHostMode value) { }

	public void set_InvokeLocal(bool value) { }

	[CompilerGenerated]
	public void set_InvokeLocalMode(RpcInvokeLocalMode value) { }

	[CompilerGenerated]
	public void set_Key(uint value) { }

	[CompilerGenerated]
	public void set_TickAligned(bool value) { }

}

