namespace PlayFab;

internal class PlayFabSettingsRedirect : PlayFabApiSettings
{
	private readonly Func<PlayFabSharedSettings> GetSO; //Field offset: 0x38

	public override bool CompressResponses
	{
		 get { } //Length: 156
		 set { } //Length: 164
	}

	internal override bool DecompressWithDownloadHandler
	{
		 get { } //Length: 156
		 set { } //Length: 164
	}

	public override bool DisableDeviceInfo
	{
		 get { } //Length: 156
		 set { } //Length: 164
	}

	public override bool DisableFocusTimeCollection
	{
		 get { } //Length: 156
		 set { } //Length: 164
	}

	public override string ProductionEnvironmentUrl
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public override string TitleId
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	internal override string VerticalName
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public PlayFabSettingsRedirect(Func<PlayFabSharedSettings> getSO) { }

	public override bool get_CompressResponses() { }

	internal override bool get_DecompressWithDownloadHandler() { }

	public override bool get_DisableDeviceInfo() { }

	public override bool get_DisableFocusTimeCollection() { }

	public override string get_ProductionEnvironmentUrl() { }

	public override string get_TitleId() { }

	internal override string get_VerticalName() { }

	public override void set_CompressResponses(bool value) { }

	internal override void set_DecompressWithDownloadHandler(bool value) { }

	public override void set_DisableDeviceInfo(bool value) { }

	public override void set_DisableFocusTimeCollection(bool value) { }

	public override void set_ProductionEnvironmentUrl(string value) { }

	public override void set_TitleId(string value) { }

	internal override void set_VerticalName(string value) { }

}

