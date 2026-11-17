namespace System.Net;

public static class Dns
{
	private delegate GetHostByNameCallback
	{

		public GetHostByNameCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public virtual IPHostEntry EndInvoke(IAsyncResult result) { }

		public virtual IPHostEntry Invoke(string hostName) { }

	}

	private delegate GetHostEntryIPCallback
	{

		public GetHostEntryIPCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(IPAddress hostAddress, AsyncCallback callback, object object) { }

		public virtual IPHostEntry EndInvoke(IAsyncResult result) { }

		public virtual IPHostEntry Invoke(IPAddress hostAddress) { }

	}

	private delegate GetHostEntryNameCallback
	{

		public GetHostEntryNameCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public virtual IPHostEntry EndInvoke(IAsyncResult result) { }

		public virtual IPHostEntry Invoke(string hostName) { }

	}

	internal enum Mode : int
	{
		GZip = null,
		Deflate = null,
	}

	private delegate ResolveCallback
	{

		public ResolveCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		public virtual IPHostEntry EndInvoke(IAsyncResult result) { }

		public virtual IPHostEntry Invoke(string hostName) { }

	}


	private static Dns() { }

	public static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, object state) { }

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginGetHostByName(string hostName, AsyncCallback requestCallback, object stateObject) { }

	public static IAsyncResult BeginGetHostEntry(string hostNameOrAddress, AsyncCallback requestCallback, object stateObject) { }

	public static IAsyncResult BeginGetHostEntry(IPAddress address, AsyncCallback requestCallback, object stateObject) { }

	[Obsolete("Use BeginGetHostEntry instead")]
	public static IAsyncResult BeginResolve(string hostName, AsyncCallback requestCallback, object stateObject) { }

	public static IPAddress[] EndGetHostAddresses(IAsyncResult asyncResult) { }

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndGetHostByName(IAsyncResult asyncResult) { }

	public static IPHostEntry EndGetHostEntry(IAsyncResult asyncResult) { }

	[Obsolete("Use EndGetHostEntry instead")]
	public static IPHostEntry EndResolve(IAsyncResult asyncResult) { }

	private static void Error_11001(string hostName) { }

	public static IPAddress[] GetHostAddresses(string hostNameOrAddress) { }

	public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress) { }

	private static bool GetHostByAddr_icall(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(IPAddress address) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByAddress(string address) { }

	private static IPHostEntry GetHostByAddressFromString(string address, bool parse) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry GetHostByName(string hostName) { }

	private static bool GetHostByName_icall(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	public static IPHostEntry GetHostEntry(string hostNameOrAddress) { }

	public static IPHostEntry GetHostEntry(IPAddress address) { }

	public static Task<IPHostEntry> GetHostEntryAsync(IPAddress address) { }

	public static Task<IPHostEntry> GetHostEntryAsync(string hostNameOrAddress) { }

	public static string GetHostName() { }

	private static bool GetHostName_icall(out string h_name) { }

	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist) { }

	[Obsolete("Use GetHostEntry instead")]
	public static IPHostEntry Resolve(string hostName) { }

}

