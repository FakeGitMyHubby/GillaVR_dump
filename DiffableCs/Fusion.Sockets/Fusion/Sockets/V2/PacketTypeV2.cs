namespace Fusion.Sockets.V2;

[Flags]
internal enum PacketTypeV2 : byte
{
	NotifyData = null,
	NotifyAcks = null,
	Progress_Bit = null,
	LastFrag_Bit = null,
}

