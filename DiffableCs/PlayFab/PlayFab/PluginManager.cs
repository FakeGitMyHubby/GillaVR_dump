namespace PlayFab;

public class PluginManager
{
	private static readonly PluginManager Instance; //Field offset: 0x0
	private ConcurrentDictionary<PluginContractKey, IPlayFabPlugin> plugins; //Field offset: 0x10

	private static PluginManager() { }

	private PluginManager() { }

	private ITransportPlugin CreatePlayFabTransportPlugin() { }

	private IPlayFabPlugin CreatePlugin() { }

	public static T GetPlugin(PluginContract contract, string instanceName = null) { }

	private IPlayFabPlugin GetPluginInternal(PluginContract contract, string instanceName) { }

	public static void SetPlugin(IPlayFabPlugin plugin, PluginContract contract, string instanceName = null) { }

	private void SetPluginInternal(IPlayFabPlugin plugin, PluginContract contract, string instanceName) { }

}

