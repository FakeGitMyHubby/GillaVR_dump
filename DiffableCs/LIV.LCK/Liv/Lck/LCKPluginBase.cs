namespace Liv.Lck;

public abstract class LCKPluginBase : IComparable<InternedString>
{
	[CompilerGenerated]
	private LckService <LckService>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x18

	protected bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected LckService LckService
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
	protected bool get_IsInitialized() { }

	[CompilerGenerated]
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

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	private void set_LckService(LckService value) { }

	public void Shutdown() { }

}

