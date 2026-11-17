namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[NullableContext(1)]
public interface IJEnumerable`1 : T, CallbackArray<Action>
{

	public IJEnumerable<JToken> Item
	{
		 get { } //Length: 0
	}

	public IJEnumerable<JToken> get_Item(object key) { }

}

