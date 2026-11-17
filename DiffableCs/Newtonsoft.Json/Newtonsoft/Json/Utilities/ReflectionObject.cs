namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class ReflectionObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<object> ctor; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal object <Create>b__0(object[] args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public MethodCall<object, object> call; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		internal object <Create>b__1(object target) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0`1
	{
		[Nullable(0)]
		public PropertyInfo propertyInfo; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		[NullableContext(0)]
		internal void <CreateSet>b__0(T o, object v) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly ObjectConstructor<object> <Creator>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDictionary<string, ReflectionMember> <Members>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public ObjectConstructor<object> Creator
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDictionary<string, ReflectionMember> Members
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private ReflectionObject(ObjectConstructor<object> creator) { }

	public static ReflectionObject Create(Type t, string[] memberNames) { }

	public static ReflectionObject Create(Type t, MethodBase creator, string[] memberNames) { }

	[CompilerGenerated]
	public ObjectConstructor<object> get_Creator() { }

	[CompilerGenerated]
	public IDictionary<string, ReflectionMember> get_Members() { }

	public Type GetType(string member) { }

	public object GetValue(object target, string member) { }

	public void SetValue(object target, string member, object value) { }

}

