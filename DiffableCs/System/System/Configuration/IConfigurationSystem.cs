namespace System.Configuration;

public interface IConfigurationSystem
{

	public object GetConfig(string configKey) { }

	public void Init() { }

}

