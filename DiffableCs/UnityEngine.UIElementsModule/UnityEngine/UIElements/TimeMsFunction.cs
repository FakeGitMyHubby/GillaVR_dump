namespace UnityEngine.UIElements;

internal delegate TimeMsFunction
{

	public TimeMsFunction(object object, nint method) { }

	public virtual long Invoke() { }

}

