namespace System.Security.Cryptography;

[ComVisible(True)]
[Flags]
public enum CspProviderFlags : int
{
	NoFlags = null,
	UseMachineKeyStore = null,
	UseDefaultKeyContainer = null,
	UseNonExportableKey = null,
	UseExistingKey = null,
	UseArchivableKey = null,
	UseUserProtectedKey = null,
	NoPrompt = null,
	CreateEphemeralKey = null,
}

