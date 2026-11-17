namespace Mono.Net.Security.Private;

internal static class CallbackHelpers
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public RemoteCertificateValidationCallback callback; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <PublicToMono>b__0(string h, X509Certificate c, X509Chain ch, MonoSslPolicyErrors e) { }

	}

	[CompilerGenerated]
	private struct <CreateStream>d__18 : TResult
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		public MonoTlsStream <>4__this; //Field offset: 0x20
		public WebConnectionTunnel tunnel; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private Socket <socket>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	internal static LocalCertSelectionCallback MonoToInternal(MonoLocalCertificateSelectionCallback callback) { }

	internal static MonoRemoteCertificateValidationCallback PublicToMono(RemoteCertificateValidationCallback callback) { }

}

