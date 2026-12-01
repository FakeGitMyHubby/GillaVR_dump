namespace Newtonsoft.Json.Serialization;

public interface IAttributeProvider
{

	public IList<Attribute> GetAttributes(bool inherit) { }

	public IList<Attribute> GetAttributes(Type attributeType, bool inherit) { }

}

