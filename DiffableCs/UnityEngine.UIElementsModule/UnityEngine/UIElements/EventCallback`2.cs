namespace UnityEngine.UIElements;

public delegate EventCallback`2
{

	public EventCallback`2(object object, nint method) { }

	public virtual void Invoke(TEventType evt, TCallbackArgs userArgs) { }

}

