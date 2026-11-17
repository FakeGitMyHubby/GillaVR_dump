namespace Mono.Unity;

internal static class UnityTls
{
	public enum unitytls_ciphersuite : uint
	{
		UNITYTLS_CIPHERSUITE_INVALID = null,
	}

	public enum unitytls_error_code : uint
	{
		UNITYTLS_SUCCESS = null,
		UNITYTLS_INVALID_ARGUMENT = null,
		UNITYTLS_INVALID_FORMAT = null,
		UNITYTLS_INVALID_PASSWORD = null,
		UNITYTLS_INVALID_STATE = null,
		UNITYTLS_BUFFER_OVERFLOW = null,
		UNITYTLS_OUT_OF_MEMORY = null,
		UNITYTLS_INTERNAL_ERROR = null,
		UNITYTLS_NOT_SUPPORTED = null,
		UNITYTLS_ENTROPY_SOURCE_FAILED = null,
		UNITYTLS_STREAM_CLOSED = null,
		UNITYTLS_DER_PARSE_ERROR = null,
		UNITYTLS_KEY_PARSE_ERROR = null,
		UNITYTLS_SSL_ERROR = null,
		UNITYTLS_USER_CUSTOM_ERROR_START = null,
		UNITYTLS_USER_WOULD_BLOCK = null,
		UNITYTLS_USER_WOULD_BLOCK_READ = null,
		UNITYTLS_USER_WOULD_BLOCK_WRITE = null,
		UNITYTLS_USER_READ_FAILED = null,
		UNITYTLS_USER_WRITE_FAILED = null,
		UNITYTLS_USER_UNKNOWN_ERROR = null,
		UNITYTLS_SSL_NEEDS_VERIFY = null,
		UNITYTLS_HANDSHAKE_STEP = null,
		UNITYTLS_USER_CUSTOM_ERROR_END = null,
	}

	public struct unitytls_errorstate
	{
		private uint magic; //Field offset: 0x0
		public unitytls_error_code code; //Field offset: 0x4
		private ulong reserved; //Field offset: 0x8

	}

	public struct unitytls_key
	{

	}

	public struct unitytls_key_ref
	{
		public ulong handle; //Field offset: 0x0

	}

	public enum unitytls_log_level : uint
	{
		UNITYTLS_LOGLEVEL_MIN = null,
		UNITYTLS_LOGLEVEL_FATAL = null,
		UNITYTLS_LOGLEVEL_ERROR = null,
		UNITYTLS_LOGLEVEL_WARN = null,
		UNITYTLS_LOGLEVEL_INFO = null,
		UNITYTLS_LOGLEVEL_DEBUG = null,
		UNITYTLS_LOGLEVEL_TRACE = null,
		UNITYTLS_LOGLEVEL_MAX = null,
	}

	public enum unitytls_protocol : uint
	{
		UNITYTLS_PROTOCOL_TLS_1_0 = null,
		UNITYTLS_PROTOCOL_TLS_1_1 = null,
		UNITYTLS_PROTOCOL_TLS_1_2 = null,
		UNITYTLS_PROTOCOL_INVALID = null,
	}

	public struct unitytls_tlsctx
	{

	}

	public struct unitytls_tlsctx_callbacks
	{
		public unitytls_tlsctx_read_callback read; //Field offset: 0x0
		public unitytls_tlsctx_write_callback write; //Field offset: 0x8
		public void* data; //Field offset: 0x10

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_certificate_callback
	{

		public unitytls_tlsctx_certificate_callback(object object, nint method) { }

		public virtual void Invoke(void* userData, unitytls_tlsctx* ctx, byte* cn, nint cnLen, unitytls_x509name* caList, nint caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	}

	public struct unitytls_tlsctx_protocolrange
	{
		public unitytls_protocol min; //Field offset: 0x0
		public unitytls_protocol max; //Field offset: 0x4

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_read_callback
	{

		public unitytls_tlsctx_read_callback(object object, nint method) { }

		public virtual nint Invoke(void* userData, byte* buffer, nint bufferLen, unitytls_errorstate* errorState) { }

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_set_trace_level_t
	{

		public unitytls_tlsctx_set_trace_level_t(object object, nint method) { }

		public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_log_level level) { }

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_trace_callback
	{

		public unitytls_tlsctx_trace_callback(object object, nint method) { }

		public virtual void Invoke(void* userData, unitytls_tlsctx* ctx, byte* traceMessage, nint traceMessageLen) { }

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_write_callback
	{

		public unitytls_tlsctx_write_callback(object object, nint method) { }

		public virtual nint Invoke(void* userData, byte* data, nint bufferLen, unitytls_errorstate* errorState) { }

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_tlsctx_x509verify_callback
	{

		public unitytls_tlsctx_x509verify_callback(object object, nint method) { }

		public virtual unitytls_x509verify_result Invoke(void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	}

	public struct unitytls_x509_ref
	{
		public ulong handle; //Field offset: 0x0

	}

	public struct unitytls_x509list
	{

	}

	public struct unitytls_x509list_ref
	{
		public ulong handle; //Field offset: 0x0

	}

	public struct unitytls_x509name
	{

	}

	[UnmanagedFunctionPointer(2)]
	public delegate unitytls_x509verify_callback
	{

		public unitytls_x509verify_callback(object object, nint method) { }

		public virtual unitytls_x509verify_result Invoke(void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState) { }

	}

	[Flags]
	public enum unitytls_x509verify_result : uint
	{
		UNITYTLS_X509VERIFY_SUCCESS = null,
		UNITYTLS_X509VERIFY_NOT_DONE = null,
		UNITYTLS_X509VERIFY_FATAL_ERROR = null,
		UNITYTLS_X509VERIFY_FLAG_EXPIRED = null,
		UNITYTLS_X509VERIFY_FLAG_REVOKED = null,
		UNITYTLS_X509VERIFY_FLAG_CN_MISMATCH = null,
		UNITYTLS_X509VERIFY_FLAG_NOT_TRUSTED = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_NOT_TRUSTED = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_EXPIRED = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_MISSING = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_SKIP_VERIFY = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_OTHER = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_FUTURE = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_FUTURE = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_KEY_USAGE = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_EXT_KEY_USAGE = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_NS_CERT_TYPE = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_MD = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_PK = null,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_KEY = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_MD = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_PK = null,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_KEY = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR1 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR2 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR3 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR4 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR5 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR6 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR7 = null,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR8 = null,
		UNITYTLS_X509VERIFY_FLAG_UNKNOWN_ERROR = null,
	}

	private static unitytls_interface_struct marshalledInterface; //Field offset: 0x0

	public static bool IsSupported
	{
		 get { } //Length: 24
	}

	public static unitytls_interface_struct NativeInterface
	{
		 get { } //Length: 196
	}

	public static bool get_IsSupported() { }

	public static unitytls_interface_struct get_NativeInterface() { }

	private static nint GetUnityTlsInterface() { }

}

