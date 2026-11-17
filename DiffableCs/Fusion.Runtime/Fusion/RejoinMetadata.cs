namespace Fusion;

internal struct RejoinMetadata
{
	private const int RejoinAttemptsMax = null; //Field offset: 0x0
	public bool TryingToReconnect; //Field offset: 0x0
	public bool TryingMoveSessionToNewRoom; //Field offset: 0x1
	public int RejoinAttempts; //Field offset: 0x4
	public AppSettings AppSettings; //Field offset: 0x8
	public StartGameArgs StartGameArgs; //Field offset: 0x10

	public RejoinMetadata() { }

	public void Reset() { }

}

