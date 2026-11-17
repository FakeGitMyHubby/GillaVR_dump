namespace SouthPointe.Serialization.MessagePack;

public class CamelCaseNamingStrategy : IEquatable<T>
{

	public CamelCaseNamingStrategy() { }

	public string OnPack(string name, MapDefinition definition) { }

	public string OnUnpack(string name, MapDefinition definition) { }

}

