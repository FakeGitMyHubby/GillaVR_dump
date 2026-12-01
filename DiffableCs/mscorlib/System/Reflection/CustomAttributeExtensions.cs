namespace System.Reflection;

public static class CustomAttributeExtensions
{

	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	public static T GetCustomAttribute(Assembly element) { }

	public static T GetCustomAttribute(MemberInfo element) { }

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	public static T GetCustomAttribute(MemberInfo element, bool inherit) { }

	public static IEnumerable<Attribute> GetCustomAttributes(Assembly element) { }

	public static IEnumerable<Attribute> GetCustomAttributes(MemberInfo element) { }

	public static IEnumerable<Attribute> GetCustomAttributes(Assembly element, Type attributeType) { }

	public static IEnumerable<Attribute> GetCustomAttributes(MemberInfo element, Type attributeType) { }

	public static IEnumerable<T> GetCustomAttributes(Assembly element) { }

	public static IEnumerable<T> GetCustomAttributes(MemberInfo element) { }

	public static IEnumerable<Attribute> GetCustomAttributes(MemberInfo element, Type attributeType, bool inherit) { }

	public static IEnumerable<T> GetCustomAttributes(MemberInfo element, bool inherit) { }

	public static bool IsDefined(MemberInfo element, Type attributeType) { }

}

