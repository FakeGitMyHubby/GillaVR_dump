namespace Newtonsoft.Json.Linq.JsonPath;

internal class RootFilter : PathFilter
{
	public static readonly RootFilter Instance; //Field offset: 0x0

	private static RootFilter() { }

	private RootFilter() { }

	public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, JsonSelectSettings settings) { }

}

