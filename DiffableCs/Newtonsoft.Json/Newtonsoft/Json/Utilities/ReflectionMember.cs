namespace Newtonsoft.Json.Utilities;

internal class ReflectionMember
{
	private Type <MemberType>k__BackingField; //Field offset: 0x10
	private Func<object, object> <Getter>k__BackingField; //Field offset: 0x18
	private Action<object, object> <Setter>k__BackingField; //Field offset: 0x20

	public Func<object, object> Getter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type MemberType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Action<object, object> Setter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReflectionMember() { }

	public Func<object, object> get_Getter() { }

	public Type get_MemberType() { }

	public Action<object, object> get_Setter() { }

	public void set_Getter(Func<object, object> value) { }

	public void set_MemberType(Type value) { }

	public void set_Setter(Action<object, object> value) { }

}

