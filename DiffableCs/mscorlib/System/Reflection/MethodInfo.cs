namespace System.Reflection;

public abstract class MethodInfo : MethodBase
{

	internal virtual int GenericParameterCount
	{
		 get { } //Length: 40
	}

	public override MemberTypes MemberType
	{
		 get { } //Length: 8
	}

	public virtual ParameterInfo ReturnParameter
	{
		 get { } //Length: 40
	}

	public virtual Type ReturnType
	{
		 get { } //Length: 40
	}

	protected MethodInfo() { }

	public virtual Delegate CreateDelegate(Type delegateType) { }

	public virtual Delegate CreateDelegate(Type delegateType, object target) { }

	public override bool Equals(object obj) { }

	internal virtual int get_GenericParameterCount() { }

	public override MemberTypes get_MemberType() { }

	public virtual ParameterInfo get_ReturnParameter() { }

	public virtual Type get_ReturnType() { }

	public abstract MethodInfo GetBaseDefinition() { }

	public override Type[] GetGenericArguments() { }

	public virtual MethodInfo GetGenericMethodDefinition() { }

	public override int GetHashCode() { }

	public virtual MethodInfo MakeGenericMethod(Type[] typeArguments) { }

	public static bool op_Equality(MethodInfo left, MethodInfo right) { }

	public static bool op_Inequality(MethodInfo left, MethodInfo right) { }

}

