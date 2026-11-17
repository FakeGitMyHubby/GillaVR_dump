namespace System.Runtime.Remoting.Proxies;

[AttributeUsage(4)]
[ComVisible(True)]
public class ProxyAttribute : Attribute, T1
{

	public virtual MarshalByRefObject CreateInstance(Type serverType) { }

	public virtual RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext) { }

	[ComVisible(True)]
	public void GetPropertiesForNewContext(IConstructionCallMessage msg) { }

	[ComVisible(True)]
	public bool IsContextOK(Context ctx, IConstructionCallMessage msg) { }

}

