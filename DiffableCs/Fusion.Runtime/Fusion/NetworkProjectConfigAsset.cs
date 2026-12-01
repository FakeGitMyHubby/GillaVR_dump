namespace Fusion;

public class NetworkProjectConfigAsset
{
	public enum InvokeRenderModes : int
	{
		NotInBatchMode = null,
		Always = null,
		NotInEditorAsServer = null,
		NotInBatchModeAndEditorAsServer = null,
	}

	public NetworkProjectConfig Config; //Field offset: 0x20
	public List<INetworkPrefabSource> Prefabs; //Field offset: 0x28
	public NetworkPrefabTableOptions PrefabOptions; //Field offset: 0x30
	public SerializableSimulationBehaviourMeta[] BehaviourMeta; //Field offset: 0x38

	public static NetworkProjectConfigAsset Global
	{
		 get { } //Length: 64
	}

	public static bool IsGlobalLoaded
	{
		 get { } //Length: 64
	}

	public NetworkProjectConfigAsset() { }

	private static string GenerateDefaultContents() { }

	public static NetworkProjectConfigAsset get_Global() { }

	public static bool get_IsGlobalLoaded() { }

	protected override void OnDisable() { }

	private void OnEnable() { }

	public static bool TryGetGlobal(out NetworkProjectConfigAsset global) { }

	public static void UnloadGlobal() { }

}

