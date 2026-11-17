namespace System.Net.Configuration;

public sealed class ProxyElement : ConfigurationElement
{
	private struct __StaticArrayInitTypeSize=2024
	{

	}

	public enum AutoDetectValues : int
	{
		False = null,
		True = null,
		Unspecified = null,
	}

	public enum BypassOnLocalValues : int
	{
		False = null,
		True = null,
		Unspecified = null,
	}


	public AutoDetectValues AutoDetect
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public BypassOnLocalValues BypassOnLocal
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public Uri ProxyAddress
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public Uri ScriptLocation
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public UseSystemDefaultValues UseSystemDefault
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public ProxyElement() { }

	public AutoDetectValues get_AutoDetect() { }

	public BypassOnLocalValues get_BypassOnLocal() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public Uri get_ProxyAddress() { }

	public Uri get_ScriptLocation() { }

	public UseSystemDefaultValues get_UseSystemDefault() { }

	public void set_AutoDetect(AutoDetectValues value) { }

	public void set_BypassOnLocal(BypassOnLocalValues value) { }

	public void set_ProxyAddress(Uri value) { }

	public void set_ScriptLocation(Uri value) { }

	public void set_UseSystemDefault(UseSystemDefaultValues value) { }

}

