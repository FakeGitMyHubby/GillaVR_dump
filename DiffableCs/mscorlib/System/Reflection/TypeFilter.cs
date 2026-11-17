namespace System.Reflection;

public delegate TypeFilter
{

	public TypeFilter(object object, nint method) { }

	public virtual bool Invoke(Type m, object filterCriteria) { }

}

