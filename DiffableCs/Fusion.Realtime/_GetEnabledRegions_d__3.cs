//Type is in global namespace

private sealed class <GetEnabledRegions>d__3 : PlayFabRequestEvent<RegisterPlayFabUserRequest>
{
	public int <>1__state; //Field offset: 0x10
	public AsyncTaskMethodBuilder<List<RegionInfo>> <>t__builder; //Field offset: 0x18
	public string appId; //Field offset: 0x30
	public CancellationToken cancellationToken; //Field offset: 0x38
	private AppSettings <appSettings>5__1; //Field offset: 0x40
	private RealtimeClient <client>5__2; //Field offset: 0x48
	private RegionHandler <regionHandler>5__3; //Field offset: 0x50
	private List<RegionInfo> <list>5__4; //Field offset: 0x58
	private PhotonAppSettings <global>5__5; //Field offset: 0x60
	private List<RegionInfo> <>s__6; //Field offset: 0x68
	private RegionHandler <>s__7; //Field offset: 0x70
	private Enumerator<Region> <>s__8; //Field offset: 0x78
	private Region <region>5__9; //Field offset: 0x90
	private TaskAwaiter<List<RegionInfo>> <>u__1; //Field offset: 0x98
	private TaskAwaiter<RegionHandler> <>u__2; //Field offset: 0xA0
	private TaskAwaiter <>u__3; //Field offset: 0xA8

	public <GetEnabledRegions>d__3() { }

	private void MoveNext() { }

	private void SetStateMachine(IAsyncStateMachine stateMachine) { }

}

