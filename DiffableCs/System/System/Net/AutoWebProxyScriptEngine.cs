namespace System.Net;

internal class AutoWebProxyScriptEngine
{
	private Uri <AutomaticConfigurationScript>k__BackingField; //Field offset: 0x10
	private bool <AutomaticallyDetectSettings>k__BackingField; //Field offset: 0x18

	public bool AutomaticallyDetectSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Uri AutomaticConfigurationScript
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AutoWebProxyScriptEngine(WebProxy proxy, bool useRegistry) { }

	public void Abort(ref int syncStatus) { }

	public void CheckForChanges() { }

	public void Close() { }

	public bool get_AutomaticallyDetectSettings() { }

	public Uri get_AutomaticConfigurationScript() { }

	public bool GetProxies(Uri destination, out IList<string> proxyList) { }

	public bool GetProxies(Uri destination, out IList<string> proxyList, ref int syncStatus) { }

	public void set_AutomaticallyDetectSettings(bool value) { }

	public void set_AutomaticConfigurationScript(Uri value) { }

}

