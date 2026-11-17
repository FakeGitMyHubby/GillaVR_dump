namespace System.Configuration;

[DefaultMember("Item")]
public abstract class ApplicationSettingsBase : SettingsBase, T
{

	public event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingChangingEventHandler SettingChanging
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingsLoadedEventHandler SettingsLoaded
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingsSavingEventHandler SettingsSaving
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public override SettingsContext Context
	{
		 get { } //Length: 56
	}

	public override object Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public override SettingsPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public override SettingsPropertyValueCollection PropertyValues
	{
		 get { } //Length: 56
	}

	public override SettingsProviderCollection Providers
	{
		 get { } //Length: 56
	}

	public string SettingsKey
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected ApplicationSettingsBase() { }

	protected ApplicationSettingsBase(IComponent owner) { }

	protected ApplicationSettingsBase(IComponent owner, string settingsKey) { }

	protected ApplicationSettingsBase(string settingsKey) { }

	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void add_SettingChanging(SettingChangingEventHandler value) { }

	public void add_SettingsLoaded(SettingsLoadedEventHandler value) { }

	public void add_SettingsSaving(SettingsSavingEventHandler value) { }

	public override SettingsContext get_Context() { }

	public override object get_Item(string propertyName) { }

	public override SettingsPropertyCollection get_Properties() { }

	public override SettingsPropertyValueCollection get_PropertyValues() { }

	public override SettingsProviderCollection get_Providers() { }

	public string get_SettingsKey() { }

	public object GetPreviousVersion(string propertyName) { }

	protected virtual void OnPropertyChanged(object sender, PropertyChangedEventArgs e) { }

	protected virtual void OnSettingChanging(object sender, SettingChangingEventArgs e) { }

	protected virtual void OnSettingsLoaded(object sender, SettingsLoadedEventArgs e) { }

	protected virtual void OnSettingsSaving(object sender, CancelEventArgs e) { }

	public void Reload() { }

	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void remove_SettingChanging(SettingChangingEventHandler value) { }

	public void remove_SettingsLoaded(SettingsLoadedEventHandler value) { }

	public void remove_SettingsSaving(SettingsSavingEventHandler value) { }

	public void Reset() { }

	public override void Save() { }

	public override void set_Item(string propertyName, object value) { }

	public void set_SettingsKey(string value) { }

	public virtual void Upgrade() { }

}

