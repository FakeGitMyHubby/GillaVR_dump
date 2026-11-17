namespace System.Reflection;

public delegate MemberFilter
{

	public MemberFilter(object object, nint method) { }

	public virtual bool Invoke(MemberInfo m, object filterCriteria) { }

}

