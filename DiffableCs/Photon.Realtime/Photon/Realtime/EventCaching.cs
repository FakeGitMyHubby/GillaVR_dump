namespace Photon.Realtime;

public enum EventCaching : byte
{
	DoNotCache = null,
	AddToRoomCache = null,
	AddToRoomCacheGlobal = null,
	RemoveFromRoomCache = null,
	RemoveFromRoomCacheForActorsLeft = null,
	SliceIncreaseIndex = null,
	SliceSetIndex = null,
	SlicePurgeIndex = null,
	SlicePurgeUpToIndex = null,
}

