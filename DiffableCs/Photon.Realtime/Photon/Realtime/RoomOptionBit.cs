namespace Photon.Realtime;

[Flags]
internal enum RoomOptionBit : int
{
	CheckUserOnJoin = null,
	DeleteCacheOnLeave = null,
	SuppressRoomEvents = null,
	PublishUserId = null,
	DeleteNullProps = null,
	BroadcastPropsChangeToAll = null,
	SuppressPlayerInfo = null,
}

