namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
public class ReflectionValueProvider : BaseRenderFunc<BeginXRPassData, UnsafeGraphContext>
{
	private readonly MemberInfo _memberInfo; //Field offset: 0x10

	public ReflectionValueProvider(MemberInfo memberInfo) { }

	public object GetValue(object target) { }

	public void SetValue(object target, object value) { }

}

