namespace Fusion.Statistics;

public class TimeStatisticsPage : FusionStatisticsPage
{
	private LineChart _rtt; //Field offset: 0x38
	private LineChart _inputReceiveDelta; //Field offset: 0x40
	private LineChart _timeResets; //Field offset: 0x48
	private LineChart _stateReceiveDelta; //Field offset: 0x50
	private LineChart _simulationTimeOffset; //Field offset: 0x58
	private LineChart _simulationSpeed; //Field offset: 0x60
	private LineChart _interpolationOffset; //Field offset: 0x68
	private LineChart _interpolationSpeed; //Field offset: 0x70
	private LineChart _inputDelay; //Field offset: 0x78
	private float _lastRTT; //Field offset: 0x80

	public override string PageName
	{
		 get { } //Length: 64
	}

	public TimeStatisticsPage() { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public override void Render() { }

}

