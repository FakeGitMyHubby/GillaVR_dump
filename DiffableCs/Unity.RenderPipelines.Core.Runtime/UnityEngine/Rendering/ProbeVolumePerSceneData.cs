namespace UnityEngine.Rendering;

public class ProbeVolumePerSceneData : MonoBehaviour
{
	internal struct ObsoletePerScenarioData
	{
		public int sceneHash; //Field offset: 0x0
		public TextAsset cellDataAsset; //Field offset: 0x8
		public TextAsset cellOptionalDataAsset; //Field offset: 0x10

	}

	internal struct ProbeLayerMask
	{
		public RenderingLayerMask mask; //Field offset: 0x0
		public string name; //Field offset: 0x8

	}

	internal ProbeVolumeBakingSet serializedBakingSet; //Field offset: 0x20
	internal string sceneGUID; //Field offset: 0x28
	internal ObsoleteProbeVolumeAsset obsoleteAsset; //Field offset: 0x30
	internal TextAsset obsoleteCellSharedDataAsset; //Field offset: 0x38
	internal TextAsset obsoleteCellSupportDataAsset; //Field offset: 0x40
	private List<ObsoleteSerializablePerScenarioDataItem> obsoleteSerializedScenarios; //Field offset: 0x48

	public ProbeVolumeBakingSet bakingSet
	{
		 get { } //Length: 8
	}

	public ProbeVolumePerSceneData() { }

	internal void Clear() { }

	public ProbeVolumeBakingSet get_bakingSet() { }

	internal void Initialize() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal void QueueSceneLoading() { }

	internal void QueueSceneRemoval() { }

	internal bool ResolveCellData() { }

}

