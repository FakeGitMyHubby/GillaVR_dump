namespace System.Security.Cryptography.X509Certificates;

internal static class X509Helper2
{

	internal static X509ChainImpl CreateChainImpl(bool useMachineContext) { }

	internal static void ExportAsPEM(X509Certificate certificate, Stream stream, bool includeHumanReadableForm) { }

	internal static Exception GetInvalidChainContextException() { }

	internal static X509Certificate GetMonoCertificate(X509Certificate2 certificate) { }

	internal static long GetSubjectNameHash(X509Certificate certificate) { }

	public static bool IsValid(X509ChainImpl impl) { }

	internal static void ThrowIfContextInvalid(X509ChainImpl impl) { }

}

