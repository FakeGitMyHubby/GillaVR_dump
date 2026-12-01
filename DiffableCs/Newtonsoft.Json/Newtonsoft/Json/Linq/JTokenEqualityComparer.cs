namespace Newtonsoft.Json.Linq;

public class JTokenEqualityComparer : KeyedCollection<string, JsonSchemaNode>
{

	public JTokenEqualityComparer() { }

	public bool Equals(JToken x, JToken y) { }

	public int GetHashCode(JToken obj) { }

}

