namespace Liv.Lck;

public class AnotherExamplePlugin : LCKPluginBase
{

	public override string PluginName
	{
		 get { } //Length: 64
	}

	public override string PluginVersion
	{
		 get { } //Length: 64
	}

	public AnotherExamplePlugin() { }

	public void DoSomethingElse() { }

	public override string get_PluginName() { }

	public override string get_PluginVersion() { }

	protected override void OnInitialize() { }

	protected override void OnShutdown() { }

}

