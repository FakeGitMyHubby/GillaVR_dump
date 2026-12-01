namespace SouthPointe.Serialization.MessagePack;

public class DefaultNamingStrategy : PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest>
{

	public DefaultNamingStrategy() { }

	public string OnPack(string name, MapDefinition definition) { }

	public string OnUnpack(string name, MapDefinition definition) { }

}

