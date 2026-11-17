namespace System.ComponentModel;

public class LicenseContext : T
{

	public virtual LicenseUsageMode UsageMode
	{
		 get { } //Length: 8
	}

	public LicenseContext() { }

	public virtual LicenseUsageMode get_UsageMode() { }

	public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly) { }

	public virtual object GetService(Type type) { }

	public virtual void SetSavedLicenseKey(Type type, string key) { }

}

