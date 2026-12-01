namespace System.Runtime.Remoting.Proxies;

public class ProxyAttribute : Attribute, IDictionary<TKey, TValue>
{

	public virtual MarshalByRefObject CreateInstance(Type serverType) { }

	public virtual RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext) { }

	public void GetPropertiesForNewContext(IConstructionCallMessage msg) { }

	public bool IsContextOK(Context ctx, IConstructionCallMessage msg) { }

}

