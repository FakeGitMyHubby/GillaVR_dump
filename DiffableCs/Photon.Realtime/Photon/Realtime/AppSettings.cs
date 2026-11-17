namespace Photon.Realtime;

public class AppSettings
{
	public string AppIdRealtime; //Field offset: 0x10
	public string AppIdFusion; //Field offset: 0x18
	public string AppIdQuantum; //Field offset: 0x20
	public string AppIdChat; //Field offset: 0x28
	public string AppIdVoice; //Field offset: 0x30
	public string AppIdVideo; //Field offset: 0x38
	public string AppVersion; //Field offset: 0x40
	public bool UseNameServer; //Field offset: 0x48
	public string FixedRegion; //Field offset: 0x50
	public string BestRegionSummaryFromStorage; //Field offset: 0x58
	public string Server; //Field offset: 0x60
	public ushort Port; //Field offset: 0x68
	public string ProxyServer; //Field offset: 0x70
	public ConnectionProtocol Protocol; //Field offset: 0x78
	public bool EnableProtocolFallback; //Field offset: 0x79
	public AuthModeOption AuthMode; //Field offset: 0x7C
	public bool EnableLobbyStatistics; //Field offset: 0x80
	public LogLevel NetworkLogging; //Field offset: 0x81
	public LogLevel ClientLogging; //Field offset: 0x82

	public string AppIdVoiceOrVideo
	{
		 get { } //Length: 48
	}

	public bool IsBestRegion
	{
		 get { } //Length: 28
	}

	public bool IsDefaultNameServer
	{
		 get { } //Length: 28
	}

	public bool IsDefaultPort
	{
		 get { } //Length: 16
	}

	public bool IsMasterServerAddress
	{
		 get { } //Length: 16
	}

	public AppSettings() { }

	public AppSettings(AppSettings original = null) { }

	[CompilerGenerated]
	private void <ToStringFull>g__AppendAppIdIfNotEmpty|33_0(List<string> list, string label, string value) { }

	public ClientAppType ClientTypeDetect() { }

	public AppSettings CopyTo(AppSettings target) { }

	public string get_AppIdVoiceOrVideo() { }

	public bool get_IsBestRegion() { }

	public bool get_IsDefaultNameServer() { }

	public bool get_IsDefaultPort() { }

	public bool get_IsMasterServerAddress() { }

	public string GetAppId(ClientAppType ct) { }

	private string HideAppId(string appId) { }

	public static bool IsAppId(string val) { }

	public string ToStringFull() { }

}

