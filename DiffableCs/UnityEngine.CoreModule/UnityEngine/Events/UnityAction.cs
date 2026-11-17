namespace UnityEngine.Events;

public delegate UnityAction
{

	public UnityAction(object object, nint method) { }

	public virtual void Invoke() { }

}

