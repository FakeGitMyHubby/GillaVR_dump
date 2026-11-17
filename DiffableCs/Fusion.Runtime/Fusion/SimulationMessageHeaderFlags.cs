namespace Fusion;

[Flags]
internal enum SimulationMessageHeaderFlags : byte
{
	None = null,
	Internal = null,
	Rpc = null,
	ReliableData = null,
	AllowRoundtrip = null,
	Reliable = null,
	TickAligned = null,
	HasTargetObject = null,
	HasTargetPlayer = null,
}

