namespace Fusion;

public class ClientTimeTrace
{
	private readonly long Timestamp; //Field offset: 0x10
	private readonly int Player; //Field offset: 0x18
	private int Frames; //Field offset: 0x1C
	private double FrameDeltaTime; //Field offset: 0x20
	private bool PacketReceived; //Field offset: 0x28
	private int PacketNumber; //Field offset: 0x2C
	private int Packets; //Field offset: 0x30
	private double PacketDeltaTime; //Field offset: 0x38
	private double RoundTripTime; //Field offset: 0x40
	private TimeFeedback PacketFeedback; //Field offset: 0x48

	internal string File
	{
		 get { } //Length: 292
	}

	internal string Folder
	{
		 get { } //Length: 112
	}

	internal ClientTimeTrace(int player, Resolved tickRate) { }

	internal string get_File() { }

	internal string get_Folder() { }

	internal void OnFeedback(TimeFeedback packetFeedback) { }

	internal void OnFrame(double frameDeltaTime) { }

	internal void OnPacket(int packetNumber, double packetDeltaTime, double roundTripTime) { }

	public static void Replay(TimeSyncConfiguration tsc, string inPath, string outPath) { }

	private void WriteHeaders(Resolved tickRate) { }

	private void WriteLine() { }

}

