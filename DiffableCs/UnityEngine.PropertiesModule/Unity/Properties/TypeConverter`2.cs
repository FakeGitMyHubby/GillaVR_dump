namespace Unity.Properties;

public delegate TypeConverter`2
{

	public TypeConverter`2(object object, nint method) { }

	public virtual TValue Invoke(ref TContainer value) { }

}

