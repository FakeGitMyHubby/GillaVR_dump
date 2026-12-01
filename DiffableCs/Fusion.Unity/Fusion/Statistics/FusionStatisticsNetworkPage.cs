namespace Fusion.Statistics;

public class FusionStatisticsNetworkPage : FusionStatisticsPage
{
	private LineChart _rtt; //Field offset: 0x38
	private LineChart _inBandwidth; //Field offset: 0x40
	private LineChart _outBandwidth; //Field offset: 0x48
	private LineChart _inPackets; //Field offset: 0x50
	private LineChart _outPackets; //Field offset: 0x58
	private LineChart _inputInBandwidth; //Field offset: 0x60
	private LineChart _inputOutBandwidth; //Field offset: 0x68
	private LineChart _outPacketsGame; //Field offset: 0x70
	private LineChart _outPacketsReliable; //Field offset: 0x78
	private LineChart _outPacketsStreaming; //Field offset: 0x80
	private LineChart _gameQueueDepth; //Field offset: 0x88
	private LineChart _reliableQueueDepth; //Field offset: 0x90
	private LineChart _fragmentGroupsLost; //Field offset: 0x98
	private LineChart _fragmentGroupSize; //Field offset: 0xA0
	private float _lastRTT; //Field offset: 0xA8

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionStatisticsNetworkPage() { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public override void Render() { }

}

