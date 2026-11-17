namespace Fusion.Statistics;

public class FusionStatisticsSimulationPage : FusionStatisticsPage
{
	[Header("References")]
	[SerializeField]
	private LineChart _forwardTick; //Field offset: 0x38
	[SerializeField]
	private LineChart _resimTick; //Field offset: 0x40
	[SerializeField]
	private LineChart _objUpdateIn; //Field offset: 0x48
	[SerializeField]
	private LineChart _objUpdateOut; //Field offset: 0x50

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionStatisticsSimulationPage() { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public override void Render() { }

}

