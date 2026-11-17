namespace System.Net;

[Flags]
internal enum ContextFlagsPal : int
{
	None = null,
	Delegate = null,
	MutualAuth = null,
	ReplayDetect = null,
	SequenceDetect = null,
	Confidentiality = null,
	UseSessionKey = null,
	AllocateMemory = null,
	Connection = null,
	InitExtendedError = null,
	AcceptExtendedError = null,
	InitStream = null,
	AcceptStream = null,
	InitIntegrity = null,
	AcceptIntegrity = null,
	InitManualCredValidation = null,
	InitUseSuppliedCreds = null,
	InitIdentify = null,
	AcceptIdentify = null,
	ProxyBindings = null,
	AllowMissingBindings = null,
	UnverifiedTargetName = null,
}

