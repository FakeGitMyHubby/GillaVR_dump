namespace Liv.Lck.Recorder;

internal struct MuxerConfig
{
	public string outputPath; //Field offset: 0x0
	public uint videoBitrate; //Field offset: 0x8
	public uint audioBitrate; //Field offset: 0xC
	public uint width; //Field offset: 0x10
	public uint height; //Field offset: 0x14
	public uint framerate; //Field offset: 0x18
	public uint samplerate; //Field offset: 0x1C
	public uint channels; //Field offset: 0x20
	public uint numberOfTracks; //Field offset: 0x24
	public bool realtimeOutput; //Field offset: 0x28

}

