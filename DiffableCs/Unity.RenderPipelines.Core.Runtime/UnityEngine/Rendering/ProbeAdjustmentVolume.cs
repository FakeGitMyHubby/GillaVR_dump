namespace UnityEngine.Rendering;

public class ProbeAdjustmentVolume : MonoBehaviour, T
{
	private sealed class <>c__DisplayClass63_1
	{
		public VolumeComponent profileComponent; //Field offset: 0x10

		public <>c__DisplayClass63_1() { }

		internal bool <EvaluateVolumeDefaultState>b__1(VolumeComponent x) { }

	}

	public enum Mode : int
	{
		InvalidateProbes = null,
		OverrideValidityThreshold = null,
		ApplyVirtualOffset = null,
		OverrideVirtualOffsetSettings = null,
		OverrideSkyDirection = null,
		OverrideSampleCount = null,
		OverrideRenderingLayerMask = null,
		IntensityScale = null,
	}

	public enum RenderingLayerMaskOperation : int
	{
		Override = null,
		Add = null,
		Remove = null,
	}

	public enum Shape : int
	{
		Box = null,
		Sphere = null,
	}

	public Shape shape; //Field offset: 0x20
	public Vector3 size; //Field offset: 0x24
	public float radius; //Field offset: 0x30
	public Mode mode; //Field offset: 0x34
	public float intensityScale; //Field offset: 0x38
	public float overriddenDilationThreshold; //Field offset: 0x3C
	public Vector3 virtualOffsetRotation; //Field offset: 0x40
	public float virtualOffsetDistance; //Field offset: 0x4C
	public float geometryBias; //Field offset: 0x50
	public float virtualOffsetThreshold; //Field offset: 0x54
	public float rayOriginBias; //Field offset: 0x58
	public Vector3 skyDirection; //Field offset: 0x5C
	internal Vector3 skyShadingDirectionRotation; //Field offset: 0x68
	public int directSampleCount; //Field offset: 0x74
	public int indirectSampleCount; //Field offset: 0x78
	public int sampleCountMultiplier; //Field offset: 0x7C
	public int maxBounces; //Field offset: 0x80
	public int skyOcclusionSampleCount; //Field offset: 0x84
	public int skyOcclusionMaxBounces; //Field offset: 0x88
	public RenderingLayerMaskOperation renderingLayerMaskOperation; //Field offset: 0x8C
	public byte renderingLayerMask; //Field offset: 0x90
	private Version version; //Field offset: 0x94
	public bool invalidateProbes; //Field offset: 0x98
	public bool overrideDilationThreshold; //Field offset: 0x99

	public ProbeAdjustmentVolume() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

