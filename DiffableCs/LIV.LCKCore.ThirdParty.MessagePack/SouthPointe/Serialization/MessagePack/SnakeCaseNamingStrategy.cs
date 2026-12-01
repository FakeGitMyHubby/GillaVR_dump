namespace SouthPointe.Serialization.MessagePack;

public class SnakeCaseNamingStrategy : T
{

	public SnakeCaseNamingStrategy() { }

	public string OnPack(string name, MapDefinition definition) { }

	public string OnUnpack(string name, MapDefinition definition) { }

}

