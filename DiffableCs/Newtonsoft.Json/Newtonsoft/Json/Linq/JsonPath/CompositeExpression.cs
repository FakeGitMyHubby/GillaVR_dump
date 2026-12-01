namespace Newtonsoft.Json.Linq.JsonPath;

internal class CompositeExpression : QueryExpression
{
	private List<QueryExpression> <Expressions>k__BackingField; //Field offset: 0x18

	public List<QueryExpression> Expressions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CompositeExpression(QueryOperator operator) { }

	public List<QueryExpression> get_Expressions() { }

	public override bool IsMatch(JToken root, JToken t, JsonSelectSettings settings) { }

	public void set_Expressions(List<QueryExpression> value) { }

}

