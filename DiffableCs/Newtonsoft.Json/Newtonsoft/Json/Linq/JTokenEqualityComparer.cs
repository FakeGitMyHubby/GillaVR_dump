namespace Newtonsoft.Json.Linq;

public class JTokenEqualityComparer : T
{

	public JTokenEqualityComparer() { }

	[NullableContext(2)]
	public bool Equals(JToken x, JToken y) { }

	[NullableContext(1)]
	public int GetHashCode(JToken obj) { }

}

