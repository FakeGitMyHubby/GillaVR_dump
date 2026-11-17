namespace Fusion;

[AddComponentMenu("Fusion/Fusion Boostrap Debug GUI")]
[RequireComponent(typeof(FusionBootstrap))]
[ScriptHelp(BackColor = 7)]
public class FusionBootstrapDebugGUI : Behaviour
{
	[InlineHelp]
	public bool EnableHotkeys; //Field offset: 0x20
	[InlineHelp]
	public GUISkin BaseSkin; //Field offset: 0x28
	private FusionBootstrap _networkDebugStart; //Field offset: 0x30
	private string _clientCount; //Field offset: 0x38
	private Dictionary<Stage, string> _nicifiedStageNames; //Field offset: 0x40

	private bool IsMultiplePeerMode
	{
		 get { } //Length: 40
	}

	public FusionBootstrapDebugGUI() { }

	protected virtual void Awake() { }

	public static Dictionary<T, string> ConvertEnumToNicifiedNameLookup(string prefix = null, Dictionary<T, string> nonalloc = null) { }

	protected FusionBootstrap EnsureNetworkDebugStartExists() { }

	private bool get_IsMultiplePeerMode() { }

	protected int GetClientCount() { }

	protected virtual void OnGUI() { }

	protected virtual void OnValidate() { }

	protected virtual void Start() { }

	private void StartHostWithClients(FusionBootstrap nds) { }

	private void StartMultipleAutoClients(FusionBootstrap nds) { }

	private void StartMultipleClients(FusionBootstrap nds) { }

	private void StartMultipleSharedClients(FusionBootstrap nds) { }

	private void StartServerWithClients(FusionBootstrap nds) { }

	private void Update() { }

	protected void ValidateClientCount() { }

}

