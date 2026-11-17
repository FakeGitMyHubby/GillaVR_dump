namespace Unity.Properties;

public delegate PropertySetter`2
{

	public PropertySetter`2(object object, nint method) { }

	public virtual void Invoke(ref TContainer container, TValue value) { }

}

