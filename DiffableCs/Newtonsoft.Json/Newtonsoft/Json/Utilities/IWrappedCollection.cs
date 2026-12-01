namespace Newtonsoft.Json.Utilities;

internal interface IWrappedCollection : T, KeyValuePair<ulong, __Canon>, T
{

	public object UnderlyingCollection
	{
		 get { } //Length: 0
	}

	public object get_UnderlyingCollection() { }

}

