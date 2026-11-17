namespace Fusion.Statistics;

public class FusionBehaviourStats : MonoBehaviour
{
	[SerializeField]
	private Text _name; //Field offset: 0x20
	[SerializeField]
	private Text _runCount; //Field offset: 0x28
	[SerializeField]
	private Text _time; //Field offset: 0x30
	private StatAccumulator _runCountAccum; //Field offset: 0x38
	private StatAccumulator _execTimeAccum; //Field offset: 0x4C
	private Type _behaviour; //Field offset: 0x60
	private FusionBehaviourStatisticsPage _behaviourPage; //Field offset: 0x68

	public Type BehaviourType
	{
		 get { } //Length: 8
	}

	public FusionBehaviourStats() { }

	public void AccumulateRunAndTime(FusionBehaviourStatisticsPage statisticsPage) { }

	public void DeleteBehaviourStat() { }

	public Type get_BehaviourType() { }

	public void RefreshView() { }

	public void Setup(Type BehaviourType, FusionBehaviourStatisticsPage behaviourPage) { }

}

