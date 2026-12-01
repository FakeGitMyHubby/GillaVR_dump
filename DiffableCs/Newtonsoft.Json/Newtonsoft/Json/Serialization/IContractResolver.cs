namespace Newtonsoft.Json.Serialization;

public interface IContractResolver
{

	public JsonContract ResolveContract(Type type) { }

}

