namespace Fusion.Statistics;

public class FusionStatisticsRoot : FusionMonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FusionStatisticsRoot, string> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToggleMultiPeerPanel>b__27_0(FusionStatisticsRoot root) { }

	}

	private sealed class <>c__DisplayClass6_0
	{
		public FusionStatisticsNetworkObjectPage objectPage; //Field offset: 0x10
		public FusionStatisticsNetworkObjectStats <>4__this; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <Setup>b__0() { }

	}

	private static FusionStatisticsRoot <ActiveRoot>k__BackingField; //Field offset: 0x0
	public static List<FusionStatisticsRoot> Roots; //Field offset: 0x8
	private static Side _anchorSide; //Field offset: 0x10
	private MultipleOptionsPanel _multipleOptionsPrefab; //Field offset: 0x20
	private Text _peerText; //Field offset: 0x28
	private Button _collapseButton; //Field offset: 0x30
	private Button _multiPeerButton; //Field offset: 0x38
	private Button _anchorButton; //Field offset: 0x40
	private RectTransform _sideBar; //Field offset: 0x48
	private Dropdown _pagesDropdown; //Field offset: 0x50
	public RectTransform PagesContent; //Field offset: 0x58
	private FusionStatistics _statistics; //Field offset: 0x60
	private MultipleOptionsPanel _peerOptionsInstance; //Field offset: 0x68
	private bool _collapsed; //Field offset: 0x70
	private RectTransform _rectTransform; //Field offset: 0x78
	private Vector2 _originAnchoredPosition; //Field offset: 0x80

	public static FusionStatisticsRoot ActiveRoot
	{
		 get { } //Length: 88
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

	private void <SetupPagesDropdown>g__OnDropdownChanged|26_0(int selected) { }

	private void <ToggleMultiPeerPanel>b__27_1(FusionStatisticsRoot root) { }

	internal void EnsureCorrectAnchor() { }

	public static FusionStatisticsRoot get_ActiveRoot() { }

	public bool get_IsVisible() { }

	public FusionStatistics get_Statistics() { }

	private IEnumerator MoveToPosition(Vector2 target, float duration) { }

	private static void ResetStaticFields() { }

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

