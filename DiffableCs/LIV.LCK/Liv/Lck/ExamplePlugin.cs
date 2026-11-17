namespace Liv.Lck;

public class ExamplePlugin : LCKPluginBase
{

	public override string PluginName
	{
		 get { } //Length: 64
	}

	public override string PluginVersion
	{
		 get { } //Length: 64
	}

	public ExamplePlugin() { }

	public void DoSomething() { }

	public override string get_PluginName() { }

	public override string get_PluginVersion() { }

	protected override void OnInitialize() { }

	private void OnRecordingStarted(LckResult result) { }

	private void OnRecordingStopped(LckResult result) { }

	protected override void OnShutdown() { }

}

