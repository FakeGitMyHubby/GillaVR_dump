namespace System.Net.Security;

internal static class NegotiateStreamPal
{

	internal static SecurityStatusPal AcceptSecurityContext(SafeFreeCredentials credentialsHandle, ref SafeDeleteContext securityContext, ContextFlagsPal requestedContextFlags, SecurityBuffer[] inSecurityBufferArray, SecurityBuffer outSecurityBuffer, ref ContextFlagsPal contextFlags) { }

	internal static SafeFreeCredentials AcquireCredentialsHandle(string package, bool isServer, NetworkCredential credential) { }

	internal static SafeFreeCredentials AcquireDefaultCredential(string package, bool isServer) { }

	internal static SecurityStatusPal CompleteAuthToken(ref SafeDeleteContext securityContext, SecurityBuffer[] inSecurityBufferArray) { }

	internal static Win32Exception CreateExceptionFromError(SecurityStatusPal statusCode) { }

	private static SecurityStatusPal EstablishSecurityContext(SafeFreeNegoCredentials credential, ref SafeDeleteContext context, string targetName, ContextFlagsPal inFlags, SecurityBuffer inputBuffer, SecurityBuffer outputBuffer, ref ContextFlagsPal outFlags) { }

	private static bool GssInitSecurityContext(ref SafeGssContextHandle context, SafeGssCredHandle credential, bool isNtlm, SafeGssNameHandle targetName, GssFlags inFlags, byte[] buffer, out byte[] outputBuffer, out uint outFlags, out int isNtlmUsed) { }

	private static int GssUnwrap(SafeGssContextHandle context, byte[] buffer, int offset, int count) { }

	private static byte[] GssWrap(SafeGssContextHandle context, bool encrypt, byte[] buffer, int offset, int count) { }

	internal static SecurityStatusPal InitializeSecurityContext(SafeFreeCredentials credentialsHandle, ref SafeDeleteContext securityContext, string spn, ContextFlagsPal requestedContextFlags, SecurityBuffer[] inSecurityBufferArray, SecurityBuffer outSecurityBuffer, ref ContextFlagsPal contextFlags) { }

	internal static int MakeSignature(SafeDeleteContext securityContext, byte[] buffer, int offset, int count, ref byte[] output) { }

	internal static string QueryContextAuthenticationPackage(SafeDeleteContext securityContext) { }

	internal static string QueryContextClientSpecifiedSpn(SafeDeleteContext securityContext) { }

	internal static int QueryMaxTokenSize(string package) { }

	internal static int VerifySignature(SafeDeleteContext securityContext, byte[] buffer, int offset, int count) { }

}

