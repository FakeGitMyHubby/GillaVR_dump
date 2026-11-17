namespace Liv.Lck;

public class LCKPlugins
{
	private static LCKPlugins _instance; //Field offset: 0x0
	private static readonly object _lock; //Field offset: 0x8
	private Dictionary<Type, ILCKPlugin> _pluginsByType; //Field offset: 0x10
	private Dictionary<string, ILCKPlugin> _pluginsByName; //Field offset: 0x18
	private bool _isInitialized; //Field offset: 0x20

	public static LCKPlugins Instance
	{
		 get { } //Length: 440
	}

	public bool IsInitialized
	{
		 get { } //Length: 8
	}

	public int PluginCount
	{
		 get { } //Length: 80
	}

	private static LCKPlugins() { }

	private LCKPlugins() { }

	public void Clear() { }

	public static LCKPlugins get_Instance() { }

	public bool get_IsInitialized() { }

	public int get_PluginCount() { }

	public IEnumerable<ILCKPlugin> GetAllPlugins() { }

	public T GetPlugin() { }

	public ILCKPlugin GetPlugin(string pluginName) { }

	public IEnumerable<T> GetPluginsOfType() { }

	public bool HasPlugin() { }

	public bool HasPlugin(string pluginName) { }

	public void Initialize(LckService lckService) { }

	internal void RegisterPlugin(ILCKPlugin plugin) { }

	public void UnregisterPlugin(ILCKPlugin plugin) { }

}

