namespace Fusion.Statistics;

[DisallowMultipleComponent]
[ScriptHelp(BackColor = 5)]
public class FusionStatistics : SimulationBehaviour, Func<string, bool>, T, Func<string, InternedString>, T
{
	public const ScriptHeaderBackColor StatisticsBackColor = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Canvas <GlobalStatisticsCanvas>k__BackingField; //Field offset: 0x0
	private const string STATS_ROOT_PREFAB_PATH = null; //Field offset: 0x0
	private const string STATS_DEFAULT_CONFIG_ASSET_PATH = null; //Field offset: 0x0
	[CompilerGenerated]
	private static FusionStatisticsConfig <Config>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static int <EstimateFusionAfterUpdatesPerSecond>k__BackingField; //Field offset: 0x10
	private FusionStatisticsRoot _statsRootPrefab; //Field offset: 0x48
	private FusionStatisticsRoot _statsRootInstance; //Field offset: 0x50
	private List<FusionStatisticsPage> _pages; //Field offset: 0x58
	private int _currentPage; //Field offset: 0x60
	private float _refreshTime; //Field offset: 0x64
	private int _updatesPerSecond; //Field offset: 0x68
	private float _updateTime; //Field offset: 0x6C

	public static FusionStatisticsConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	public static int EstimateFusionAfterUpdatesPerSecond
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 76
	}

	public static Canvas GlobalStatisticsCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public List<FusionStatisticsPage> Pages
	{
		 get { } //Length: 8
	}

	public FusionStatisticsRoot Root
	{
		 get { } //Length: 8
	}

	public FusionStatistics() { }

	public void AfterUpdate() { }

	private void Awake() { }

	public void ChangePage(FusionStatisticsPage page) { }

	public void ChangePage(int newPage) { }

	public void Despawned(NetworkRunner runner, bool hasState) { }

	private void DestroyWithError(string error) { }

	private void Fusion.ISpawned.Spawned() { }

	[CompilerGenerated]
	public static FusionStatisticsConfig get_Config() { }

	[CompilerGenerated]
	public static int get_EstimateFusionAfterUpdatesPerSecond() { }

	[CompilerGenerated]
	public static Canvas get_GlobalStatisticsCanvas() { }

	public List<FusionStatisticsPage> get_Pages() { }

	public FusionStatisticsRoot get_Root() { }

	private void GetResources() { }

	private void HandleActiveRoot() { }

	private void InitCanvasRoot() { }

	[CompilerGenerated]
	private static void set_Config(FusionStatisticsConfig value) { }

	[CompilerGenerated]
	private static void set_EstimateFusionAfterUpdatesPerSecond(int value) { }

	[CompilerGenerated]
	private static void set_GlobalStatisticsCanvas(Canvas value) { }

	private void SetupPages(FusionStatisticsManager statisticsManager) { }

	private void Update() { }

}

