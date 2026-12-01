namespace UnityEngine.Rendering;

public class ProbeVolumeSceneData
{
	internal Object parentAsset; //Field offset: 0x10
	internal SerializedDictionary<string, Bounds> obsoleteSceneBounds; //Field offset: 0x18
	internal SerializedDictionary<string, bool> obsoleteHasProbeVolumes; //Field offset: 0x20

	public ProbeVolumeSceneData(Object parentAsset) { }

	public void SetParentObject(Object parent) { }

}

