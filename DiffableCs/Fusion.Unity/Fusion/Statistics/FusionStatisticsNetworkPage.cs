namespace Fusion.Statistics;

public class FusionStatisticsNetworkPage : FusionStatisticsPage
{
	[Header("References")]
	[SerializeField]
	private LineChart _rtt; //Field offset: 0x38
	[SerializeField]
	private LineChart _inBandwidth; //Field offset: 0x40
	[SerializeField]
	private LineChart _outBandwidth; //Field offset: 0x48
	[SerializeField]
	private LineChart _inPackets; //Field offset: 0x50
	[SerializeField]
	private LineChart _outPackets; //Field offset: 0x58
	[SerializeField]
	private LineChart _inputInBandwidth; //Field offset: 0x60
	[SerializeField]
	private LineChart _inputOutBandwidth; //Field offset: 0x68
	[SerializeField]
	private LineChart _outPacketsGame; //Field offset: 0x70
	[SerializeField]
	private LineChart _outPacketsReliable; //Field offset: 0x78
	[SerializeField]
	private LineChart _outPacketsStreaming; //Field offset: 0x80
	[SerializeField]
	private LineChart _gameQueueDepth; //Field offset: 0x88
	[SerializeField]
	private LineChart _reliableQueueDepth; //Field offset: 0x90
	[SerializeField]
	private LineChart _fragmentGroupsLost; //Field offset: 0x98
	[SerializeField]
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

