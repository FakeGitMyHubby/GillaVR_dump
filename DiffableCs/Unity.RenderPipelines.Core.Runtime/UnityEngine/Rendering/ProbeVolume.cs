namespace UnityEngine.Rendering;

public class ProbeVolume : MonoBehaviour
{
	private sealed class <>c__DisplayClass142_0
	{
		public Cell cell; //Field offset: 0x10

		public <>c__DisplayClass142_0() { }

		internal bool <HasActiveStreamingRequest>b__0(CellStreamingRequest x) { }

	}

	private enum Version : int
	{
		Initial = null,
		LocalMode = null,
		InvertOverrideLevels = null,
		Count = null,
	}

	private Version version; //Field offset: 0x20
	public bool globalVolume; //Field offset: 0x24
	public Mode mode; //Field offset: 0x28
	public Vector3 size; //Field offset: 0x2C
	public bool overrideRendererFilters; //Field offset: 0x38
	public float minRendererVolumeSize; //Field offset: 0x3C
	public LayerMask objectLayerMask; //Field offset: 0x40
	public int lowestSubdivLevelOverride; //Field offset: 0x44
	public int highestSubdivLevelOverride; //Field offset: 0x48
	public bool overridesSubdivLevels; //Field offset: 0x4C
	internal bool mightNeedRebaking; //Field offset: 0x4D
	internal Matrix4x4 cachedTransform; //Field offset: 0x50
	internal int cachedHashCode; //Field offset: 0x90
	public bool fillEmptySpaces; //Field offset: 0x94

	public ProbeVolume() { }

	private void Awake() { }

}

