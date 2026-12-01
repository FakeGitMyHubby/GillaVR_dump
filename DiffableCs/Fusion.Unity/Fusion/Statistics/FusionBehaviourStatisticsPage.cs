namespace Fusion.Statistics;

public class FusionBehaviourStatisticsPage : FusionStatisticsPage
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, string> <>9__13_0; //Field offset: 0x8
		public static Func<bool, bool> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <AddBehaviourStat>b__14_1(bool r) { }

		internal string <OpenAddBehaviourPanel>b__13_0(Type t) { }

	}

	private enum ComponentType : int
	{
		None = null,
		Renderer = null,
		Behaviour = null,
	}

	private RectTransform _content; //Field offset: 0x38
	private FusionBehaviourStats _behaviourStatsPrefab; //Field offset: 0x40
	private MultipleOptionsPanel _addBehaviourPanelPrefab; //Field offset: 0x48
	private MultipleOptionsPanel _addBehaviourPanelInstance; //Field offset: 0x50
	private Type[] _allBehaviours; //Field offset: 0x58
	private List<FusionBehaviourStats> _stats; //Field offset: 0x60
	private bool _showFun; //Field offset: 0x68

	public bool DisplayingFun
	{
		 get { } //Length: 8
	}

	public override string PageName
	{
		 get { } //Length: 64
	}

	public FusionBehaviourStatisticsPage() { }

	private void AddBehaviourStat(Type type) { }

	public override void AfterFusionUpdate() { }

	public void DeleteStat(FusionBehaviourStats fusionBehaviourStats) { }

	public void DisplayFixedUpdateNetwork(bool value) { }

	public bool get_DisplayingFun() { }

	public override string get_PageName() { }

	public override void Init() { }

	public void OpenAddBehaviourPanel() { }

	public override void Render() { }

}

