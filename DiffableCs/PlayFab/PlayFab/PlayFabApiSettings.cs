namespace PlayFab;

public class PlayFabApiSettings
{
	private string _ProductionEnvironmentUrl; //Field offset: 0x10
	public readonly Dictionary<string, string> _requestGetParams; //Field offset: 0x18
	[CompilerGenerated]
	private string <TitleId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <VerticalName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <DisableDeviceInfo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <DisableFocusTimeCollection>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <CompressResponses>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private bool <DecompressWithDownloadHandler>k__BackingField; //Field offset: 0x33

	public virtual bool CompressResponses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal virtual bool DecompressWithDownloadHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual bool DisableDeviceInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual bool DisableFocusTimeCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal virtual string VerticalName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PlayFabApiSettings() { }

	[CompilerGenerated]
	public virtual bool get_CompressResponses() { }

	[CompilerGenerated]
	internal virtual bool get_DecompressWithDownloadHandler() { }

	[CompilerGenerated]
	public virtual bool get_DisableDeviceInfo() { }

	[CompilerGenerated]
	public virtual bool get_DisableFocusTimeCollection() { }

	public virtual string get_ProductionEnvironmentUrl() { }

	public virtual Dictionary<string, string> get_RequestGetParams() { }

	[CompilerGenerated]
	public virtual string get_TitleId() { }

	[CompilerGenerated]
	internal virtual string get_VerticalName() { }

	public virtual string GetFullUrl(string apiCall, Dictionary<string, string> getParams) { }

	[CompilerGenerated]
	public virtual void set_CompressResponses(bool value) { }

	[CompilerGenerated]
	internal virtual void set_DecompressWithDownloadHandler(bool value) { }

	[CompilerGenerated]
	public virtual void set_DisableDeviceInfo(bool value) { }

	[CompilerGenerated]
	public virtual void set_DisableFocusTimeCollection(bool value) { }

	public virtual void set_ProductionEnvironmentUrl(string value) { }

	[CompilerGenerated]
	public virtual void set_TitleId(string value) { }

	[CompilerGenerated]
	internal virtual void set_VerticalName(string value) { }

}

