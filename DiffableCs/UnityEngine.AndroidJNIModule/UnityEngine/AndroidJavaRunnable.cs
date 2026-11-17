namespace UnityEngine;

public delegate AndroidJavaRunnable
{

	public AndroidJavaRunnable(object object, nint method) { }

	public virtual void Invoke() { }

}

