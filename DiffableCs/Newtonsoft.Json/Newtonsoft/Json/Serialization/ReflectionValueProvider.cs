namespace Newtonsoft.Json.Serialization;

public class ReflectionValueProvider : T
{
	private readonly MemberInfo _memberInfo; //Field offset: 0x10

	public ReflectionValueProvider(MemberInfo memberInfo) { }

	public object GetValue(object target) { }

	public void SetValue(object target, object value) { }

}

