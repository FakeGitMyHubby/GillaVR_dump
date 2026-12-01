namespace Liv.Lck;

public abstract class LCKPluginBase : T
{
	private LckService <LckService>k__BackingField; //Field offset: 0x10
	private bool <IsInitialized>k__BackingField; //Field offset: 0x18

	protected bool IsInitialized
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected LckService LckService
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public abstract string PluginName
	{
		 get { } //Length: 0
	}

	public abstract string PluginVersion
	{
		 get { } //Length: 0
	}

	protected LCKPluginBase() { }

	protected bool get_IsInitialized() { }

	protected LckService get_LckService() { }

	public abstract string get_PluginName() { }

	public abstract string get_PluginVersion() { }

	protected T GetPlugin() { }

	protected ILCKPlugin GetPlugin(string pluginName) { }

	protected bool HasPlugin() { }

	protected bool HasPlugin(string pluginName) { }

	public void Initialize(LckService lckService) { }

	protected virtual void OnInitialize() { }

	protected virtual void OnShutdown() { }

	private void set_IsInitialized(bool value) { }

	private void set_LckService(LckService value) { }

	public void Shutdown() { }

}

