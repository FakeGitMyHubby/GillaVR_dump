namespace UnityEngine.InputForUI;

internal delegate EventConsumer
{

	public EventConsumer(object object, nint method) { }

	public virtual bool Invoke(in Event ev) { }

}

