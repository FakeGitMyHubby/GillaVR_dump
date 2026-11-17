namespace UnityEngine.XR.OpenXR.Features;

public class SpaceWarpFeature : OpenXRFeature
{
	public const string k_UiName = null; //Field offset: 0x0
	public const string k_OpenXRRequestedExtensions = null; //Field offset: 0x0
	public const string k_SpaceWarpFeatureId = null; //Field offset: 0x0
	private const string k_Library = null; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Check this box if motion vector uses right-handed normalized device coordinates")]
	internal bool m_UseRightHandedNDC; //Field offset: 0x69

	public bool useRightHandedNDC
	{
		 get { } //Length: 8
		 set { } //Length: 232
	}

	public SpaceWarpFeature() { }

	public bool get_useRightHandedNDC() { }

	private static bool Internal_SetSpaceWarpRightHandedNDC(bool useRightHandedNDC) { }

	private static XrResult MetaSetAppSpacePosition(float x, float y, float z) { }

	private static XrResult MetaSetAppSpaceRotation(float x, float y, float z, float w) { }

	private static XrResult MetaSetSpaceWarp(bool enabled) { }

	protected internal override bool OnInstanceCreate(ulong xrInstance) { }

	public void set_useRightHandedNDC(bool value) { }

	public static bool SetAppSpacePosition(Vector3 position) { }

	public static bool SetAppSpaceRotation(Quaternion rotation) { }

	public static bool SetSpaceWarp(bool enabled) { }

}

