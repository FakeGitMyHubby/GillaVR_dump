namespace System;

internal delegate IOAsyncCallback
{

	public IOAsyncCallback(object object, nint method) { }

	public virtual void Invoke(IOAsyncResult ioares) { }

}

