namespace Newtonsoft.Json.Serialization;

public class DefaultNamingStrategy : NamingStrategy
{

	public DefaultNamingStrategy() { }

	[NullableContext(1)]
	protected override string ResolvePropertyName(string name) { }

}

