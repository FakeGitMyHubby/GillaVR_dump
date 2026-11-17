namespace UnityEngine.UIElements;

internal delegate LoadResourceFunction
{

	public LoadResourceFunction(object object, nint method) { }

	public virtual Object Invoke(string pathName, Type type, float dpiScaling) { }

}

