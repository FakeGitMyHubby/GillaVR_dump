namespace Oculus.Platform;

public static class Http
{

	public static Request<string> Get(string url) { }

	public static Request<string> GetToFile(string url, string diskFile) { }

	public static Request<string> MultiPartPost(string url, string filepathParamName, string filepath, string accessToken, Dictionary<string, string> postParams) { }

	public static Request<string> Post(string url) { }

	public static void SetTransferNotificationCallback(Callback<HttpTransferUpdate> callback) { }

	public static Request<long> StartTransfer(string url, Dictionary<string, string> headers) { }

	public static Request<bool> Write(long transferId, byte[] bytes, nuint length) { }

	public static Request WriteEom(long transferId) { }

}

