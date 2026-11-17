namespace System.Net;

public class FtpWebResponse : WebResponse, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<X509CertificateCollection> <>9__114_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal X509CertificateCollection <get_ClientCertificates>b__114_0() { }

	}

	internal Stream _responseStream; //Field offset: 0x20
	private long _contentLength; //Field offset: 0x28
	private Uri _responseUri; //Field offset: 0x30
	private FtpStatusCode _statusCode; //Field offset: 0x38
	private string _statusLine; //Field offset: 0x40
	private WebHeaderCollection _ftpRequestHeaders; //Field offset: 0x48
	private DateTime _lastModified; //Field offset: 0x50
	private string _bannerMessage; //Field offset: 0x58
	private string _welcomeMessage; //Field offset: 0x60
	private string _exitMessage; //Field offset: 0x68

	public string BannerMessage
	{
		 get { } //Length: 8
	}

	public override long ContentLength
	{
		 get { } //Length: 8
	}

	public string ExitMessage
	{
		 get { } //Length: 8
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 336
	}

	public DateTime LastModified
	{
		 get { } //Length: 8
	}

	public override Uri ResponseUri
	{
		 get { } //Length: 8
	}

	public FtpStatusCode StatusCode
	{
		 get { } //Length: 8
	}

	public string StatusDescription
	{
		 get { } //Length: 8
	}

	public override bool SupportsHeaders
	{
		 get { } //Length: 8
	}

	public string WelcomeMessage
	{
		 get { } //Length: 8
	}

	internal FtpWebResponse(Stream responseStream, long contentLength, Uri responseUri, FtpStatusCode statusCode, string statusLine, DateTime lastModified, string bannerMessage, string welcomeMessage, string exitMessage) { }

	internal FtpWebResponse() { }

	public override void Close() { }

	public string get_BannerMessage() { }

	public override long get_ContentLength() { }

	public string get_ExitMessage() { }

	public override WebHeaderCollection get_Headers() { }

	public DateTime get_LastModified() { }

	public override Uri get_ResponseUri() { }

	public FtpStatusCode get_StatusCode() { }

	public string get_StatusDescription() { }

	public override bool get_SupportsHeaders() { }

	public string get_WelcomeMessage() { }

	public override Stream GetResponseStream() { }

	internal void SetResponseStream(Stream stream) { }

	internal void UpdateStatus(FtpStatusCode statusCode, string statusLine, string exitMessage) { }

}

