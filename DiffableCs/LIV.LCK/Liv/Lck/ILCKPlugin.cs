namespace Liv.Lck;

public interface ILCKPlugin
{

	public string PluginName
	{
		 get { } //Length: 0
	}

	public string PluginVersion
	{
		 get { } //Length: 0
	}

	public string get_PluginName() { }

	public string get_PluginVersion() { }

	public void Initialize(LckService lckService) { }

	public void Shutdown() { }

}

