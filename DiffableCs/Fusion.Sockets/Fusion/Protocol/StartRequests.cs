namespace Fusion.Protocol;

[Flags]
internal enum StartRequests : uint
{
	None = null,
	ConnectToShared = null,
	WaitForReflexiveInfo = null,
	CustomPlugin = null,
}

