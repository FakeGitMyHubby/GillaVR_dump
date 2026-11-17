namespace UnityEngine.UIElements;

internal delegate TimeFunction
{

	public TimeFunction(object object, nint method) { }

	public virtual double Invoke() { }

}

