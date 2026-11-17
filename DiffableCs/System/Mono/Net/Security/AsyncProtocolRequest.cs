namespace Mono.Net.Security;

internal abstract class AsyncProtocolRequest
{
	[CompilerGenerated]
	private struct <ProcessOperation>d__24 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public AsyncProtocolRequest <>4__this; //Field offset: 0x28
		private AsyncOperationStatus <status>5__2; //Field offset: 0x30
		private AsyncOperationStatus <newStatus>5__3; //Field offset: 0x34
		private ConfiguredTaskAwaiter<Nullable<int>> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartOperation>d__23 : TValue
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<AsyncProtocolResult> <>t__builder; //Field offset: 0x8
		public AsyncProtocolRequest <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public class unitytls_interface_struct
	{
		internal static class NetSecurityNative
		{
			internal sealed class GssApiException : Exception
			{
				private readonly Status _minorStatus; //Field offset: 0x8C

				public GssApiException(string message) { }

				public GssApiException(Status majorStatus, Status minorStatus) { }

				private static string GetGssApiDisplayStatus(Status majorStatus, Status minorStatus, string helpText) { }

				private static string GetGssApiDisplayStatus(Status status, bool isMinor) { }

			}

			internal struct GssBuffer : T
			{
				internal ulong _length; //Field offset: 0x0
				internal nint _data; //Field offset: 0x8

				internal int Copy(byte[] destination, int offset) { }

				public void Dispose() { }

				internal byte[] ToByteArray() { }

			}

			internal enum Status : uint
			{
				GSS_S_COMPLETE = null,
				GSS_S_CONTINUE_NEEDED = null,
				GSS_S_BAD_MECH = null,
				GSS_S_BAD_NAME = null,
				GSS_S_BAD_NAMETYPE = null,
				GSS_S_BAD_BINDINGS = null,
				GSS_S_BAD_STATUS = null,
				GSS_S_BAD_SIG = null,
				GSS_S_NO_CRED = null,
				GSS_S_NO_CONTEXT = null,
				GSS_S_DEFECTIVE_TOKEN = null,
				GSS_S_DEFECTIVE_CREDENTIAL = null,
				GSS_S_CREDENTIALS_EXPIRED = null,
				GSS_S_CONTEXT_EXPIRED = null,
				GSS_S_FAILURE = null,
				GSS_S_BAD_QOP = null,
				GSS_S_UNAUTHORIZED = null,
				GSS_S_UNAVAILABLE = null,
				GSS_S_DUPLICATE_ELEMENT = null,
				GSS_S_NAME_NOT_MN = null,
			}


			internal static Status DeleteSecContext(out Status minorStatus, ref nint contextHandle) { }

			internal static Status DisplayMajorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer) { }

			internal static Status DisplayMinorStatus(out Status minorStatus, Status statusValue, ref GssBuffer buffer) { }

			internal static Status ImportPrincipalName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName) { }

			internal static Status ImportUserName(out Status minorStatus, string inputName, int inputNameByteCount, out SafeGssNameHandle outputName) { }

			internal static Status InitiateCredSpNego(out Status minorStatus, SafeGssNameHandle desiredName, out SafeGssCredHandle outputCredHandle) { }

			internal static Status InitiateCredWithPassword(out Status minorStatus, bool isNtlm, SafeGssNameHandle desiredName, string password, int passwordLen, out SafeGssCredHandle outputCredHandle) { }

			internal static Status InitSecContext(out Status minorStatus, SafeGssCredHandle initiatorCredHandle, ref SafeGssContextHandle contextHandle, bool isNtlmOnly, SafeGssNameHandle targetName, uint reqFlags, byte[] inputBytes, int inputLength, ref GssBuffer token, out uint retFlags, out int isNtlmUsed) { }

			internal static Status ReleaseCred(out Status minorStatus, ref nint credHandle) { }

			internal static void ReleaseGssBuffer(nint bufferPtr, ulong length) { }

			internal static Status ReleaseName(out Status minorStatus, ref nint inputName) { }

			private static Status Unwrap(out Status minorStatus, SafeGssContextHandle contextHandle, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

			internal static Status UnwrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

			private static Status Wrap(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

			internal static Status WrapBuffer(out Status minorStatus, SafeGssContextHandle contextHandle, bool isEncrypt, byte[] inputBytes, int offset, int count, ref GssBuffer outBuffer) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_errorstate_create_t
		{

			public unitytls_errorstate_create_t(object object, nint method) { }

			public virtual unitytls_errorstate Invoke() { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_errorstate_raise_error_t
		{

			public unitytls_errorstate_raise_error_t(object object, nint method) { }

			public virtual void Invoke(unitytls_errorstate* errorState, unitytls_error_code errorCode) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_key_free_t
		{

			public unitytls_key_free_t(object object, nint method) { }

			public virtual void Invoke(unitytls_key* key) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_key_get_ref_t
		{

			public unitytls_key_get_ref_t(object object, nint method) { }

			public virtual unitytls_key_ref Invoke(unitytls_key* key, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_key_parse_der_t
		{

			public unitytls_key_parse_der_t(object object, nint method) { }

			public virtual unitytls_key* Invoke(byte* buffer, nint bufferLen, byte* password, nint passwordLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_key_parse_pem_t
		{

			public unitytls_key_parse_pem_t(object object, nint method) { }

			public virtual unitytls_key* Invoke(byte* buffer, nint bufferLen, byte* password, nint passwordLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_random_generate_bytes_t
		{

			public unitytls_random_generate_bytes_t(object object, nint method) { }

			public virtual void Invoke(byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_create_client_t
		{

			public unitytls_tlsctx_create_client_t(object object, nint method) { }

			public virtual unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, byte* cn, nint cnLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_create_server_t
		{

			public unitytls_tlsctx_create_server_t(object object, nint method) { }

			public virtual unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_free_t
		{

			public unitytls_tlsctx_free_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_get_ciphersuite_t
		{

			public unitytls_tlsctx_get_ciphersuite_t(object object, nint method) { }

			public virtual unitytls_ciphersuite Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_get_protocol_t
		{

			public unitytls_tlsctx_get_protocol_t(object object, nint method) { }

			public virtual unitytls_protocol Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_notify_close_t
		{

			public unitytls_tlsctx_notify_close_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_process_handshake_t
		{

			public unitytls_tlsctx_process_handshake_t(object object, nint method) { }

			public virtual unitytls_x509verify_result Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_read_t
		{

			public unitytls_tlsctx_read_t(object object, nint method) { }

			public virtual nint Invoke(unitytls_tlsctx* ctx, byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_server_require_client_authentication_t
		{

			public unitytls_tlsctx_server_require_client_authentication_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_x509list_ref clientAuthCAList, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_set_certificate_callback_t
		{

			public unitytls_tlsctx_set_certificate_callback_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_certificate_callback cb, void* userData, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_set_supported_ciphersuites_t
		{

			public unitytls_tlsctx_set_supported_ciphersuites_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_ciphersuite* supportedCiphersuites, nint supportedCiphersuitesLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_set_trace_callback_t
		{

			public unitytls_tlsctx_set_trace_callback_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_trace_callback cb, void* userData, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_set_x509verify_callback_t
		{

			public unitytls_tlsctx_set_x509verify_callback_t(object object, nint method) { }

			public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_x509verify_callback cb, void* userData, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_tlsctx_write_t
		{

			public unitytls_tlsctx_write_t(object object, nint method) { }

			public virtual nint Invoke(unitytls_tlsctx* ctx, byte* data, nint bufferLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509_export_der_t
		{

			public unitytls_x509_export_der_t(object object, nint method) { }

			public virtual nint Invoke(unitytls_x509_ref cert, byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_append_der_t
		{

			public unitytls_x509list_append_der_t(object object, nint method) { }

			public virtual void Invoke(unitytls_x509list* list, byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_append_t
		{

			public unitytls_x509list_append_t(object object, nint method) { }

			public virtual void Invoke(unitytls_x509list* list, unitytls_x509_ref cert, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_create_t
		{

			public unitytls_x509list_create_t(object object, nint method) { }

			public virtual unitytls_x509list* Invoke(unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_free_t
		{

			public unitytls_x509list_free_t(object object, nint method) { }

			public virtual void Invoke(unitytls_x509list* list) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_get_ref_t
		{

			public unitytls_x509list_get_ref_t(object object, nint method) { }

			public virtual unitytls_x509list_ref Invoke(unitytls_x509list* list, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509list_get_x509_t
		{

			public unitytls_x509list_get_x509_t(object object, nint method) { }

			public virtual unitytls_x509_ref Invoke(unitytls_x509list_ref list, nint index, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509verify_default_ca_t
		{

			public unitytls_x509verify_default_ca_t(object object, nint method) { }

			public virtual unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, byte* cn, nint cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509verify_explicit_ca_t
		{

			public unitytls_x509verify_explicit_ca_t(object object, nint method) { }

			public virtual unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, unitytls_x509list_ref trustCA, byte* cn, nint cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState) { }

		}

		[UnmanagedFunctionPointer(2)]
		public delegate unitytls_x509verify_result_to_string_t
		{

			public unitytls_x509verify_result_to_string_t(object object, nint method) { }

			public virtual char* Invoke(unitytls_x509verify_result v) { }

		}

		public readonly ulong UNITYTLS_INVALID_HANDLE; //Field offset: 0x10
		public readonly unitytls_tlsctx_protocolrange UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT; //Field offset: 0x18
		public unitytls_errorstate_create_t unitytls_errorstate_create; //Field offset: 0x20
		public unitytls_errorstate_raise_error_t unitytls_errorstate_raise_error; //Field offset: 0x28
		public unitytls_key_get_ref_t unitytls_key_get_ref; //Field offset: 0x30
		public unitytls_key_parse_der_t unitytls_key_parse_der; //Field offset: 0x38
		public unitytls_key_parse_pem_t unitytls_key_parse_pem; //Field offset: 0x40
		public unitytls_key_free_t unitytls_key_free; //Field offset: 0x48
		public unitytls_x509_export_der_t unitytls_x509_export_der; //Field offset: 0x50
		public unitytls_x509list_get_ref_t unitytls_x509list_get_ref; //Field offset: 0x58
		public unitytls_x509list_get_x509_t unitytls_x509list_get_x509; //Field offset: 0x60
		public unitytls_x509list_create_t unitytls_x509list_create; //Field offset: 0x68
		public unitytls_x509list_append_t unitytls_x509list_append; //Field offset: 0x70
		public unitytls_x509list_append_der_t unitytls_x509list_append_der; //Field offset: 0x78
		public unitytls_x509list_append_der_t unitytls_x509list_append_pem; //Field offset: 0x80
		public unitytls_x509list_free_t unitytls_x509list_free; //Field offset: 0x88
		public unitytls_x509verify_default_ca_t unitytls_x509verify_default_ca; //Field offset: 0x90
		public unitytls_x509verify_explicit_ca_t unitytls_x509verify_explicit_ca; //Field offset: 0x98
		public unitytls_tlsctx_create_server_t unitytls_tlsctx_create_server; //Field offset: 0xA0
		public unitytls_tlsctx_create_client_t unitytls_tlsctx_create_client; //Field offset: 0xA8
		public unitytls_tlsctx_server_require_client_authentication_t unitytls_tlsctx_server_require_client_authentication; //Field offset: 0xB0
		public unitytls_tlsctx_set_certificate_callback_t unitytls_tlsctx_set_certificate_callback; //Field offset: 0xB8
		public unitytls_tlsctx_set_trace_callback_t unitytls_tlsctx_set_trace_callback; //Field offset: 0xC0
		public unitytls_tlsctx_set_x509verify_callback_t unitytls_tlsctx_set_x509verify_callback; //Field offset: 0xC8
		public unitytls_tlsctx_set_supported_ciphersuites_t unitytls_tlsctx_set_supported_ciphersuites; //Field offset: 0xD0
		public unitytls_tlsctx_get_ciphersuite_t unitytls_tlsctx_get_ciphersuite; //Field offset: 0xD8
		public unitytls_tlsctx_get_protocol_t unitytls_tlsctx_get_protocol; //Field offset: 0xE0
		public unitytls_tlsctx_process_handshake_t unitytls_tlsctx_process_handshake; //Field offset: 0xE8
		public unitytls_tlsctx_read_t unitytls_tlsctx_read; //Field offset: 0xF0
		public unitytls_tlsctx_write_t unitytls_tlsctx_write; //Field offset: 0xF8
		public unitytls_tlsctx_notify_close_t unitytls_tlsctx_notify_close; //Field offset: 0x100
		public unitytls_tlsctx_free_t unitytls_tlsctx_free; //Field offset: 0x108
		public unitytls_random_generate_bytes_t unitytls_random_generate_bytes; //Field offset: 0x110
		public unitytls_x509verify_result_to_string_t unitytls_x509verify_result_to_string; //Field offset: 0x118
		public unitytls_tlsctx_set_trace_level_t unitytls_tlsctx_set_trace_level; //Field offset: 0x120

		public unitytls_interface_struct() { }

	}

	[CompilerGenerated]
	private readonly MobileAuthenticatedStream <Parent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <RunSynchronously>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <UserResult>k__BackingField; //Field offset: 0x1C
	private int Started; //Field offset: 0x20
	private int RequestedSize; //Field offset: 0x24
	private int WriteRequested; //Field offset: 0x28
	private readonly object locker; //Field offset: 0x30

	public string Name
	{
		 get { } //Length: 32
	}

	public MobileAuthenticatedStream Parent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool RunSynchronously
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int UserResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync) { }

	public string get_Name() { }

	[CompilerGenerated]
	public MobileAuthenticatedStream get_Parent() { }

	[CompilerGenerated]
	public bool get_RunSynchronously() { }

	[CompilerGenerated]
	public int get_UserResult() { }

	[AsyncStateMachine(typeof(<InnerRead>d__25))]
	private Task<Nullable<int>> InnerRead(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ProcessOperation>d__24))]
	private Task ProcessOperation(CancellationToken cancellationToken) { }

	internal void RequestRead(int size) { }

	internal void RequestWrite() { }

	protected abstract AsyncOperationStatus Run(AsyncOperationStatus status) { }

	[CompilerGenerated]
	protected void set_UserResult(int value) { }

	[AsyncStateMachine(typeof(<StartOperation>d__23))]
	internal Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken) { }

	public override string ToString() { }

}

