namespace System;

[ComVisible(True)]
public abstract class MarshalByRefObject
{
	private object _identity; //Field offset: 0x10

	internal ServerIdentity ObjectIdentity
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected MarshalByRefObject() { }

	public virtual ObjRef CreateObjRef(Type requestedType) { }

	internal ServerIdentity get_ObjectIdentity() { }

	public virtual object InitializeLifetimeService() { }

	internal void set_ObjectIdentity(ServerIdentity value) { }

}

