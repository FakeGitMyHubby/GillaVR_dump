namespace Unity.Properties;

public delegate PropertyGetter`2
{

	public PropertyGetter`2(object object, nint method) { }

	public virtual TSrcValue Invoke(ref TSrcValue container) { }

}

