namespace Newtonsoft.Json.Bson;

internal class BsonObject : BsonToken, T, Dictionary<string, PseudoStateData>
{
	private readonly List<BsonProperty> _children; //Field offset: 0x20

	public override BsonType Type
	{
		 get { } //Length: 8
	}

	public BsonObject() { }

	public void Add(string name, BsonToken token) { }

	public override BsonType get_Type() { }

	public IEnumerator<BsonProperty> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

