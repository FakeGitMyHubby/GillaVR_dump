namespace Newtonsoft.Json.Utilities;

internal class ReflectionObject
{
	private sealed class <>c__DisplayClass11_0
	{
		public Func<object> ctor; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal object <Create>b__0(object[] args) { }

	}

	private sealed class <>c__DisplayClass11_1
	{
		public MethodCall<object, object> call; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		internal object <Create>b__1(object target) { }

	}

	private sealed class <>c__DisplayClass9_0`1
	{
		public PropertyInfo propertyInfo; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		internal void <CreateSet>b__0(T o, object v) { }

	}

	private readonly ObjectConstructor<object> <Creator>k__BackingField; //Field offset: 0x10
	private readonly IDictionary<string, ReflectionMember> <Members>k__BackingField; //Field offset: 0x18

	public ObjectConstructor<object> Creator
	{
		 get { } //Length: 8
	}

	public IDictionary<string, ReflectionMember> Members
	{
		 get { } //Length: 8
	}

	private ReflectionObject(ObjectConstructor<object> creator) { }

	public static ReflectionObject Create(Type t, string[] memberNames) { }

	public static ReflectionObject Create(Type t, MethodBase creator, string[] memberNames) { }

	public ObjectConstructor<object> get_Creator() { }

	public IDictionary<string, ReflectionMember> get_Members() { }

	public Type GetType(string member) { }

	public object GetValue(object target, string member) { }

	public void SetValue(object target, string member, object value) { }

}

