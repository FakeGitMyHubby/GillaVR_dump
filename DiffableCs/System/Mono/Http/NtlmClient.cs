namespace Mono.Http;

internal class NtlmClient : IEnumerator<ParsedPathComponent>
{
	private sealed class <>c__DisplayClass6_0
	{
		public MonoLocalCertificateSelectionCallback callback; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal X509Certificate <MonoToInternal>b__0(string t, X509CertificateCollection lc, X509Certificate rc, string[] ai) { }

	}

	private static readonly ConditionalWeakTable<HttpWebRequest, NtlmSession> cache; //Field offset: 0x0

	public string AuthenticationType
	{
		 get { } //Length: 64
	}

	public bool CanPreAuthenticate
	{
		 get { } //Length: 8
	}

	private static NtlmClient() { }

	public NtlmClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	public string get_AuthenticationType() { }

	public bool get_CanPreAuthenticate() { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

