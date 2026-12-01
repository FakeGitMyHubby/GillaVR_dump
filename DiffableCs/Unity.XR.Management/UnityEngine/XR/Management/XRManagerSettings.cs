namespace UnityEngine.XR.Management;

public sealed class XRManagerSettings : ScriptableObject
{
	private class XrInitializeAnalytic : PlayFabRequestEvent<RemoveGroupInvitationRequest>
	{
		private Nullable<BuildEvent> data; //Field offset: 0x10

		public XrInitializeAnalytic(BuildEvent data) { }

		public bool TryGatherData(out IData data, out Exception error) { }

	}

	private bool m_InitializationComplete; //Field offset: 0x18
	private bool m_RequiresSettingsUpdate; //Field offset: 0x19
	private bool m_AutomaticLoading; //Field offset: 0x1A
	private bool m_AutomaticRunning; //Field offset: 0x1B
	private List<XRLoader> m_Loaders; //Field offset: 0x20
	private HashSet<XRLoader> m_RegisteredLoaders; //Field offset: 0x28
	private XRLoader <activeLoader>k__BackingField; //Field offset: 0x30

	public XRLoader activeLoader
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public IReadOnlyList<XRLoader> activeLoaders
	{
		 get { } //Length: 8
	}

	public bool automaticLoading
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool automaticRunning
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal List<XRLoader> currentLoaders
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isInitializationComplete
	{
		 get { } //Length: 8
	}

	public List<XRLoader> loaders
	{
		 get { } //Length: 8
	}

	internal HashSet<XRLoader> registeredLoaders
	{
		 get { } //Length: 8
	}

	public XRManagerSettings() { }

	public TDescriptor ActiveLoaderAs() { }

	private void Awake() { }

	private bool CheckGraphicsAPICompatibility(XRLoader loader) { }

	public void DeinitializeLoader() { }

	public XRLoader get_activeLoader() { }

	public IReadOnlyList<XRLoader> get_activeLoaders() { }

	public bool get_automaticLoading() { }

	public bool get_automaticRunning() { }

	internal List<XRLoader> get_currentLoaders() { }

	public bool get_isInitializationComplete() { }

	public List<XRLoader> get_loaders() { }

	internal HashSet<XRLoader> get_registeredLoaders() { }

	public IEnumerator InitializeLoader() { }

	public void InitializeLoaderSync() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void set_activeLoader(XRLoader value) { }

	public void set_automaticLoading(bool value) { }

	public void set_automaticRunning(bool value) { }

	internal void set_currentLoaders(List<XRLoader> value) { }

	private void Start() { }

	public void StartSubsystems() { }

	public void StopSubsystems() { }

	public bool TryAddLoader(XRLoader loader, int index = null) { }

	public bool TryRemoveLoader(XRLoader loader) { }

	public bool TrySetLoaders(List<XRLoader> reorderedLoaders) { }

}

