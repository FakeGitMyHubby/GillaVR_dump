namespace Fusion.Sockets.V2;

[Extension]
internal static class GenerateFlagsExtensionsExtensions_internal
{

	[Extension]
	public static bool Has(ChannelFlags flag, ChannelFlags value) { }

	[Extension]
	public static bool Has(ChannelFlags flag, ChannelFlags value, ChannelFlags mask) { }

	[Extension]
	public static bool Has(PacketTypeV2 flag, PacketTypeV2 value) { }

	[Extension]
	public static bool Has(PacketTypeV2 flag, PacketTypeV2 value, PacketTypeV2 mask) { }

	[Extension]
	public static bool HasAny(ChannelFlags flag, ChannelFlags value) { }

	[Extension]
	public static bool HasAny(PacketTypeV2 flag, PacketTypeV2 value) { }

	[Extension]
	public static bool HasNone(ChannelFlags flag, ChannelFlags value) { }

	[Extension]
	public static bool HasNone(PacketTypeV2 flag, PacketTypeV2 value) { }

	[Extension]
	public static bool HasNot(ChannelFlags flag, ChannelFlags value) { }

	[Extension]
	public static bool HasNot(ChannelFlags flag, ChannelFlags value, ChannelFlags mask) { }

	[Extension]
	public static bool HasNot(PacketTypeV2 flag, PacketTypeV2 value) { }

	[Extension]
	public static bool HasNot(PacketTypeV2 flag, PacketTypeV2 value, PacketTypeV2 mask) { }

}

