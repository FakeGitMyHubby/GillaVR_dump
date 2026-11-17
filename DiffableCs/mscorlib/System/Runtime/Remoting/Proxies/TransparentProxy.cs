namespace System.Runtime.Remoting.Proxies;

internal class TransparentProxy
{
	public RealProxy _rp; //Field offset: 0x10
	private RuntimeRemoteClassHandle _class; //Field offset: 0x18
	private bool _custom_type_info; //Field offset: 0x20

	private bool IsContextBoundObject
	{
		 get { } //Length: 28
	}

	private Context TargetContext
	{
		 get { } //Length: 24
	}

	public TransparentProxy() { }

	private bool get_IsContextBoundObject() { }

	private Context get_TargetContext() { }

	internal RuntimeType GetProxyType() { }

	private bool InCurrentContext() { }

	internal object LoadRemoteFieldNew(nint classPtr, nint fieldPtr) { }

	internal void StoreRemoteField(nint classPtr, nint fieldPtr, object arg) { }

}

