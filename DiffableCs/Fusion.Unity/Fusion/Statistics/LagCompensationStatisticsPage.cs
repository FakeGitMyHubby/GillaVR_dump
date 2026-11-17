namespace Fusion.Statistics;

public class LagCompensationStatisticsPage : FusionStatisticsPage
{
	[SerializeField]
	private RadialChart _hitboxesUsage; //Field offset: 0x38
	[SerializeField]
	[Space]
	private LineChart _totalElapsedTime; //Field offset: 0x40
	[SerializeField]
	private LineChart _advanceBufferTime; //Field offset: 0x48
	[SerializeField]
	private LineChart _updateBufferTime; //Field offset: 0x50
	[SerializeField]
	private LineChart _addOnBufferTime; //Field offset: 0x58
	[SerializeField]
	private LineChart _refitBVHTime; //Field offset: 0x60
	[SerializeField]
	private LineChart _updateBVHTime; //Field offset: 0x68
	[SerializeField]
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

