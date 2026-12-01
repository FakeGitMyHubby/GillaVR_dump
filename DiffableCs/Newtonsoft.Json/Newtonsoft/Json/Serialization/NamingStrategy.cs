namespace Newtonsoft.Json.Serialization;

public abstract class NamingStrategy
{
	private bool <ProcessDictionaryKeys>k__BackingField; //Field offset: 0x10
	private bool <ProcessExtensionDataNames>k__BackingField; //Field offset: 0x11
	private bool <OverrideSpecifiedNames>k__BackingField; //Field offset: 0x12

	public bool OverrideSpecifiedNames
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ProcessDictionaryKeys
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ProcessExtensionDataNames
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected NamingStrategy() { }

	public override bool Equals(object obj) { }

	protected bool Equals(NamingStrategy other) { }

	public bool get_OverrideSpecifiedNames() { }

	public bool get_ProcessDictionaryKeys() { }

	public bool get_ProcessExtensionDataNames() { }

	public virtual string GetDictionaryKey(string key) { }

	public virtual string GetExtensionDataName(string name) { }

	public override int GetHashCode() { }

	public virtual string GetPropertyName(string name, bool hasSpecifiedName) { }

	protected abstract string ResolvePropertyName(string name) { }

	public void set_OverrideSpecifiedNames(bool value) { }

	public void set_ProcessDictionaryKeys(bool value) { }

	public void set_ProcessExtensionDataNames(bool value) { }

}

