namespace System;

[AttributeUsage(32767, Inherited = True, AllowMultiple = False)]
public abstract class Attribute
{

	public virtual object TypeId
	{
		 get { } //Length: 4
	}

	protected Attribute() { }

	private static bool AreFieldValuesEqual(object thisValue, object thatValue) { }

	public override bool Equals(object obj) { }

	public virtual object get_TypeId() { }

	public static Attribute GetCustomAttribute(Assembly element, Type attributeType, bool inherit) { }

	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType, bool inherit) { }

	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType) { }

	public static Attribute[] GetCustomAttributes(Module element, Type attributeType, bool inherit) { }

	public static Attribute[] GetCustomAttributes(Module element, bool inherit) { }

	public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType, bool inherit) { }

	public static Attribute[] GetCustomAttributes(ParameterInfo element, bool inherit) { }

	public static Attribute[] GetCustomAttributes(MemberInfo element, bool inherit) { }

	public static Attribute[] GetCustomAttributes(MemberInfo element) { }

	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type, bool inherit) { }

	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type) { }

	public static Attribute[] GetCustomAttributes(Assembly element) { }

	public static Attribute[] GetCustomAttributes(Assembly element, bool inherit) { }

	public override int GetHashCode() { }

	private static Attribute[] InternalGetCustomAttributes(PropertyInfo element, Type type, bool inherit) { }

	private static Attribute[] InternalGetCustomAttributes(EventInfo element, Type type, bool inherit) { }

	private static bool InternalIsDefined(EventInfo element, Type attributeType, bool inherit) { }

	private static bool InternalIsDefined(PropertyInfo element, Type attributeType, bool inherit) { }

	private static Attribute[] InternalParamGetCustomAttributes(ParameterInfo parameter, Type attributeType, bool inherit) { }

	public virtual bool IsDefaultAttribute() { }

	public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit) { }

	public static bool IsDefined(MemberInfo element, Type attributeType) { }

	public virtual bool Match(object obj) { }

}

