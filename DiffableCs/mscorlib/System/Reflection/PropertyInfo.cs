namespace System.Reflection;

public abstract class PropertyInfo : MemberInfo
{

	public abstract bool CanRead
	{
		 get { } //Length: 0
	}

	public abstract bool CanWrite
	{
		 get { } //Length: 0
	}

	public virtual MethodInfo GetMethod
	{
		 get { } //Length: 20
	}

	public override MemberTypes MemberType
	{
		 get { } //Length: 8
	}

	public abstract Type PropertyType
	{
		 get { } //Length: 0
	}

	protected PropertyInfo() { }

	public override bool Equals(object obj) { }

	public abstract bool get_CanRead() { }

	public abstract bool get_CanWrite() { }

	public virtual MethodInfo get_GetMethod() { }

	public override MemberTypes get_MemberType() { }

	public abstract Type get_PropertyType() { }

	public MethodInfo GetGetMethod() { }

	public abstract MethodInfo GetGetMethod(bool nonPublic) { }

	public override int GetHashCode() { }

	public abstract ParameterInfo[] GetIndexParameters() { }

	public abstract MethodInfo GetSetMethod(bool nonPublic) { }

	public MethodInfo GetSetMethod() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual object GetValue(object obj, object[] index) { }

	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public object GetValue(object obj) { }

	public static bool op_Equality(PropertyInfo left, PropertyInfo right) { }

	public static bool op_Inequality(PropertyInfo left, PropertyInfo right) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public void SetValue(object obj, object value) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void SetValue(object obj, object value, object[] index) { }

	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

}

