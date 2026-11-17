namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
public class ReflectionAttributeProvider : T
{
	private readonly object _attributeProvider; //Field offset: 0x10

	public ReflectionAttributeProvider(object attributeProvider) { }

	public IList<Attribute> GetAttributes(bool inherit) { }

	public IList<Attribute> GetAttributes(Type attributeType, bool inherit) { }

}

