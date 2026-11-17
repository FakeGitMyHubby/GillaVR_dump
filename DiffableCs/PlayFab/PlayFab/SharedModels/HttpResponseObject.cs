namespace PlayFab.SharedModels;

public class HttpResponseObject
{
	public int code; //Field offset: 0x10
	public string status; //Field offset: 0x18
	public object data; //Field offset: 0x20

	public HttpResponseObject() { }

}

