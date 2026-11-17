namespace System.Net.Configuration;

public sealed class WebRequestModulesSection : ConfigurationSection
{

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public WebRequestModuleElementCollection WebRequestModules
	{
		 get { } //Length: 56
	}

	public WebRequestModulesSection() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public WebRequestModuleElementCollection get_WebRequestModules() { }

	protected override void InitializeDefault() { }

	protected override void PostDeserialize() { }

}

