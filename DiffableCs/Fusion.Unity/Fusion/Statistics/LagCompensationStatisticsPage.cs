namespace Fusion.Statistics;

public class LagCompensationStatisticsPage : FusionStatisticsPage
{
	private RadialChart _hitboxesUsage; //Field offset: 0x38
	private LineChart _totalElapsedTime; //Field offset: 0x40
	private LineChart _advanceBufferTime; //Field offset: 0x48
	private LineChart _updateBufferTime; //Field offset: 0x50
	private LineChart _addOnBufferTime; //Field offset: 0x58
	private LineChart _refitBVHTime; //Field offset: 0x60
	private LineChart _updateBVHTime; //Field offset: 0x68
	private LineChart _addOnBVHTime; //Field offset: 0x70

	public override string PageName
	{
		 get { } //Length: 64
	}

	public LagCompensationStatisticsPage() { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public override void Render() { }

}

