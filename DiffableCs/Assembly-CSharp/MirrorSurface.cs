//Type is in global namespace

public class MirrorSurface : MonoBehaviour
{
	public enum MicState : int
	{
		Starting = null,
		NoPermission = null,
		NoDevice = null,
		StartFailed = null,
		Stalled = null,
		SilentInput = null,
		Running = null,
	}

	private static readonly List<Transform> loose; //Field offset: 0x0
	private static readonly int TexL; //Field offset: 0x8
	private static readonly int TexR; //Field offset: 0xC
	private static readonly int LookupL; //Field offset: 0x10
	private static readonly int LookupR; //Field offset: 0x14
	private static readonly List<XRDisplaySubsystem> displays; //Field offset: 0x18
	private static readonly List<Renderer> unseen; //Field offset: 0x20
	private static readonly List<Renderer> found; //Field offset: 0x28
	private static int solid; //Field offset: 0x30
	public int textureSize; //Field offset: 0x20
	public int quest3TextureSize; //Field offset: 0x24
	public int quest2TextureSize; //Field offset: 0x28
	public int quest3FrameSkip; //Field offset: 0x2C
	public int quest2FrameSkip; //Field offset: 0x30
	public int msaa; //Field offset: 0x34
	public int quest2Msaa; //Field offset: 0x38
	public float maxDistance; //Field offset: 0x3C
	public LayerMask reflectionMask; //Field offset: 0x40
	public float farClip; //Field offset: 0x44
	public float clipOffset; //Field offset: 0x48
	public bool playersOnly; //Field offset: 0x4C
	public float thingsRange; //Field offset: 0x50
	private Camera mirrorCam; //Field offset: 0x58
	private readonly RenderTexture[] targets; //Field offset: 0x60
	private readonly Matrix4x4[] views; //Field offset: 0x68
	private readonly Matrix4x4[] projections; //Field offset: 0x70
	private readonly Matrix4x4[] lookups; //Field offset: 0x78
	private readonly Plane[] planes; //Field offset: 0x80
	private MaterialPropertyBlock block; //Field offset: 0x88
	private Renderer glass; //Field offset: 0x90
	private int size; //Field offset: 0x98
	private int skip; //Field offset: 0x9C
	private int frame; //Field offset: 0xA0
	private int samples; //Field offset: 0xA4
	private bool hooked; //Field offset: 0xA8

	private int Drawn
	{
		 get { } //Length: 24
	}

	private static MirrorSurface() { }

	public MirrorSurface() { }

	private void BeforeRender() { }

	private static Vector4 CameraSpacePlane(Matrix4x4 view, Vector3 point, Vector3 normal) { }

	private int Eyes(Camera viewer) { }

	private int get_Drawn() { }

	private void HideIfUnseen(Transform thing, Vector3 normal, int drawn) { }

	private void HideUnseen(Vector3 normal) { }

	private void Init() { }

	private static void Kill(Object o) { }

	public static void Loose(GameObject thing) { }

	private static Matrix4x4 Oblique(Matrix4x4 proj, Vector4 clipPlane) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static Matrix4x4 Reflection(Vector3 n, Vector3 point) { }

	public void Release() { }

	public void RenderFor(Camera viewer) { }

	private bool Sees(Vector3 at, Vector3 normal, float range) { }

	private void ShowUnseen() { }

	private void Start() { }

	private void Target(int e, Camera viewer) { }

}

