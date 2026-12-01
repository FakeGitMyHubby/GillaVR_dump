namespace PlayFab;

public class PlayFabApiSettings
{
	private string _ProductionEnvironmentUrl; //Field offset: 0x10
	public readonly Dictionary<string, string> _requestGetParams; //Field offset: 0x18
	private string <TitleId>k__BackingField; //Field offset: 0x20
	private string <VerticalName>k__BackingField; //Field offset: 0x28
	private bool <DisableDeviceInfo>k__BackingField; //Field offset: 0x30
	private bool <DisableFocusTimeCollection>k__BackingField; //Field offset: 0x31
	private bool <CompressResponses>k__BackingField; //Field offset: 0x32
	private bool <DecompressWithDownloadHandler>k__BackingField; //Field offset: 0x33

	public virtual bool CompressResponses
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal virtual bool DecompressWithDownloadHandler
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual bool DisableDeviceInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual bool DisableFocusTimeCollection
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual string ProductionEnvironmentUrl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual Dictionary<string, string> RequestGetParams
	{
		 get { } //Length: 8
	}

	public virtual string TitleId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal virtual string VerticalName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PlayFabApiSettings() { }

	public virtual bool get_CompressResponses() { }

	internal virtual bool get_DecompressWithDownloadHandler() { }

	public virtual bool get_DisableDeviceInfo() { }

	public virtual bool get_DisableFocusTimeCollection() { }

	public virtual string get_ProductionEnvironmentUrl() { }

	public virtual Dictionary<string, string> get_RequestGetParams() { }

	public virtual string get_TitleId() { }

	internal virtual string get_VerticalName() { }

	public virtual string GetFullUrl(string apiCall, Dictionary<string, string> getParams) { }

	public virtual void set_CompressResponses(bool value) { }

	internal virtual void set_DecompressWithDownloadHandler(bool value) { }

	public virtual void set_DisableDeviceInfo(bool value) { }

	public virtual void set_DisableFocusTimeCollection(bool value) { }

	public virtual void set_ProductionEnvironmentUrl(string value) { }

	public virtual void set_TitleId(string value) { }

	internal virtual void set_VerticalName(string value) { }

}

