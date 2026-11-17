namespace UnityEngine;

public class AndroidJavaProxy
{
	private static readonly GlobalJavaObjectRef s_JavaLangSystemClass; //Field offset: 0x0
	private static readonly nint s_HashCodeMethodID; //Field offset: 0x8
	public readonly AndroidJavaClass javaInterface; //Field offset: 0x10
	internal nint proxyObject; //Field offset: 0x18

	private static AndroidJavaProxy() { }

	public AndroidJavaProxy(string javaInterface) { }

	public AndroidJavaProxy(AndroidJavaClass javaInterface) { }

	public virtual bool equals(AndroidJavaObject obj) { }

	protected override void Finalize() { }

	internal AndroidJavaObject GetProxyObject() { }

	internal nint GetRawProxy() { }

	public virtual int hashCode() { }

	public virtual AndroidJavaObject Invoke(string methodName, object[] args) { }

	public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs) { }

	public virtual nint Invoke(string methodName, nint javaArgs) { }

	public virtual string toString() { }

}

