namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal abstract class ReflectionDelegateFactory
{

	protected ReflectionDelegateFactory() { }

	public abstract Func<T> CreateDefaultConstructor(Type type) { }

	public Func<T, object> CreateGet(MemberInfo memberInfo) { }

	public abstract Func<T, object> CreateGet(PropertyInfo propertyInfo) { }

	public abstract Func<T, object> CreateGet(FieldInfo fieldInfo) { }

	public abstract MethodCall<T, object> CreateMethodCall(MethodBase method) { }

	public abstract ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method) { }

	public Action<T, object> CreateSet(MemberInfo memberInfo) { }

	public abstract Action<T, object> CreateSet(FieldInfo fieldInfo) { }

	public abstract Action<T, object> CreateSet(PropertyInfo propertyInfo) { }

}

