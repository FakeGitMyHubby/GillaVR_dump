namespace SouthPointe.Serialization.MessagePack;

public interface IMapNamingStrategy
{

	public string OnPack(string name, MapDefinition definition) { }

	public string OnUnpack(string name, MapDefinition definition) { }

}

