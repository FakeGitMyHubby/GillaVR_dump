namespace Fusion.Statistics;

public class FusionStatisticsMemoryPage : FusionStatisticsPage
{
	[Header("Object Memory")]
	[SerializeField]
	private RadialChart _objectMemoryChart; //Field offset: 0x38
	[SerializeField]
	private RadialChart _objectFreeBlocksChart; //Field offset: 0x40
	[Header("General Memory")]
	[SerializeField]
	[Space]
	private RadialChart _generalMemoryChart; //Field offset: 0x48
	[SerializeField]
	private RadialChart _generalFreeBlocksChart; //Field offset: 0x50

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionStatisticsMemoryPage() { }

	public override void AfterFusionUpdate() { }

	public override string get_PageName() { }

	public override void Init() { }

	public override void Render() { }

}

