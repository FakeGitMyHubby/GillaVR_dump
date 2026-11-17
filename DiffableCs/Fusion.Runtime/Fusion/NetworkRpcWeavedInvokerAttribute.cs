namespace Fusion;

[AttributeUsage(64, Inherited = False, AllowMultiple = False)]
public class NetworkRpcWeavedInvokerAttribute : RpcAttributeBase
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly uint <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <HasPartialInvoker>k__BackingField; //Field offset: 0x14

	public bool HasPartialInvoker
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
	}

	public NetworkRpcWeavedInvokerAttribute(uint key) { }

	[CompilerGenerated]
	public bool get_HasPartialInvoker() { }

	[CompilerGenerated]
	public uint get_Key() { }

	[CompilerGenerated]
	public void set_HasPartialInvoker(bool value) { }

}

