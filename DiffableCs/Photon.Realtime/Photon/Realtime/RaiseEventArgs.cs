namespace Photon.Realtime;

public struct RaiseEventArgs
{
	public static readonly RaiseEventArgs Default; //Field offset: 0x0
	public EventCaching CachingOption; //Field offset: 0x0
	public byte InterestGroup; //Field offset: 0x1
	public int[] TargetActors; //Field offset: 0x8
	public ReceiverGroup Receivers; //Field offset: 0x10

	private static RaiseEventArgs() { }

}

