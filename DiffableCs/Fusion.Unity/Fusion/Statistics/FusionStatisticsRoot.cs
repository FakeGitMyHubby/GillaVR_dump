namespace Fusion.Statistics;

[ScriptHelp(BackColor = 5)]
public class FusionStatisticsRoot : FusionMonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FusionStatisticsRoot, string> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToggleMultiPeerPanel>b__27_0(FusionStatisticsRoot root) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public FusionStatisticsNetworkObjectPage objectPage; //Field offset: 0x10
		public FusionStatisticsNetworkObjectStats <>4__this; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <Setup>b__0() { }

	}

	[CompilerGenerated]
	private static FusionStatisticsRoot <ActiveRoot>k__BackingField; //Field offset: 0x0
	public static List<FusionStatisticsRoot> Roots; //Field offset: 0x8
	private static Side _anchorSide; //Field offset: 0x10
	[SerializeField]
	private MultipleOptionsPanel _multipleOptionsPrefab; //Field offset: 0x20
	[SerializeField]
	private Text _peerText; //Field offset: 0x28
	[SerializeField]
	private Button _collapseButton; //Field offset: 0x30
	[SerializeField]
	private Button _multiPeerButton; //Field offset: 0x38
	[SerializeField]
	private Button _anchorButton; //Field offset: 0x40
	[SerializeField]
	private RectTransform _sideBar; //Field offset: 0x48
	[SerializeField]
	private Dropdown _pagesDropdown; //Field offset: 0x50
	public RectTransform PagesContent; //Field offset: 0x58
	private FusionStatistics _statistics; //Field offset: 0x60
	private MultipleOptionsPanel _peerOptionsInstance; //Field offset: 0x68
	private bool _collapsed; //Field offset: 0x70
	private RectTransform _rectTransform; //Field offset: 0x78
	private Vector2 _originAnchoredPosition; //Field offset: 0x80

	public static FusionStatisticsRoot ActiveRoot
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	public bool IsVisible
	{
		 get { } //Length: 16
	}

	public FusionStatistics Statistics
	{
		 get { } //Length: 8
	}

	private static FusionStatisticsRoot() { }

	public FusionStatisticsRoot() { }

	[CompilerGenerated]
	private void <SetupPagesDropdown>g__OnDropdownChanged|26_0(int selected) { }

	[CompilerGenerated]
	private void <ToggleMultiPeerPanel>b__27_1(FusionStatisticsRoot root) { }

	internal void EnsureCorrectAnchor() { }

	[CompilerGenerated]
	public static FusionStatisticsRoot get_ActiveRoot() { }

	public bool get_IsVisible() { }

	public FusionStatistics get_Statistics() { }

	[IteratorStateMachine(typeof(<MoveToPosition>d__33))]
	private IEnumerator MoveToPosition(Vector2 target, float duration) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStaticFields() { }

	[CompilerGenerated]
	private static void set_ActiveRoot(FusionStatisticsRoot value) { }

	internal static void SetActiveRoot(FusionStatisticsRoot root) { }

	public void SetupPagesDropdown() { }

	public void SetupStatistics(FusionStatistics statistics) { }

	private void Start() { }

	public void ToggleAnchorSide() { }

	public void ToggleCollapse() { }

	public void ToggleMultiPeerPanel() { }

	private void Update() { }

}

