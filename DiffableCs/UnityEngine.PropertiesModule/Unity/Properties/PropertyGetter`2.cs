namespace Unity.Properties;

public delegate PropertyGetter`2
{

	public PropertyGetter`2(object object, nint method) { }

	public virtual TValue Invoke(ref TContainer container) { }

}

