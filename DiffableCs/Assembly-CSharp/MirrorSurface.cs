//Type is in global namespace

[RequireComponent(typeof(Renderer))]
public class MirrorSurface : MonoBehaviour
{
	private static readonly int TexL; //Field offset: 0x0
	private static readonly int TexR; //Field offset: 0x4
	private static readonly int LookupL; //Field offset: 0x8
	private static readonly int LookupR; //Field offset: 0xC
	private static readonly List<XRDisplaySubsystem> displays; //Field offset: 0x10
	private static readonly List<Renderer> unseen; //Field offset: 0x18
	private static readonly List<Renderer> found; //Field offset: 0x20
	private static int solid; //Field offset: 0x28
	[Tooltip("Size of each eye's mirror picture in the editor and on a monitor (long side).")]
	public int textureSize; //Field offset: 0x20
	[Header("On the headset")]
	[Tooltip("Each eye's mirror picture on a Quest 3 (long side).")]
	public int quest3TextureSize; //Field offset: 0x24
	[Tooltip("The same on a Quest 2.")]
	public int quest2TextureSize; //Field offset: 0x28
	[Tooltip("Re-render every Nth frame on a Quest 3. In between, the glass keeps looking up the last pictures with the matrices they were made with, so the reflection stays put in the world. (Every frame: a players-only mirror is a cheap render, and every other frame it trailed your moves - user 10-30, after Blud Slop's, which re-renders each eye every frame.)")]
	public int quest3FrameSkip; //Field offset: 0x2C
	[Tooltip("The same on a Quest 2.")]
	public int quest2FrameSkip; //Field offset: 0x30
	[Tooltip("Anti-aliasing samples for the mirror picture (1 = none): smooth edges on the reflected players.")]
	public int msaa; //Field offset: 0x34
	[Tooltip("The same on a Quest 2.")]
	public int quest2Msaa; //Field offset: 0x38
	[Tooltip("Stop rendering the mirror when the player is further than this from it (it keeps its last image).")]
	public float maxDistance; //Field offset: 0x3C
	[Tooltip("Layers the mirror can see. Leave out the first-person avatar layer.")]
	public LayerMask reflectionMask; //Field offset: 0x40
	public float farClip; //Field offset: 0x44
	[Tooltip("The reflection's near plane sits this far in front of the glass, so nothing pokes through it.")]
	public float clipOffset; //Field offset: 0x48
	[Tooltip("Clear the reflection to see-through black instead of the sky, so the glass's shader can fill what isn't reflected (the void mirror's sparkles). Give it a mask of only the players.")]
	public bool playersOnly; //Field offset: 0x4C
	private Camera mirrorCam; //Field offset: 0x50
	private readonly RenderTexture[] targets; //Field offset: 0x58
	private readonly Matrix4x4[] views; //Field offset: 0x60
	private readonly Matrix4x4[] projections; //Field offset: 0x68
	private readonly Matrix4x4[] lookups; //Field offset: 0x70
	private readonly Plane[] planes; //Field offset: 0x78
	private MaterialPropertyBlock block; //Field offset: 0x80
	private Renderer glass; //Field offset: 0x88
	private int size; //Field offset: 0x90
	private int skip; //Field offset: 0x94
	private int frame; //Field offset: 0x98
	private int samples; //Field offset: 0x9C
	private bool hooked; //Field offset: 0xA0

	private static MirrorSurface() { }

	public MirrorSurface() { }

	private void BeforeRender() { }

	private static Vector4 CameraSpacePlane(Matrix4x4 view, Vector3 point, Vector3 normal) { }

	private int Eyes(Camera viewer) { }

	private void HideUnseen(Vector3 normal) { }

	private void Init() { }

	private static void Kill(Object o) { }

	private static Matrix4x4 Oblique(Matrix4x4 proj, Vector4 clipPlane) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static Matrix4x4 Reflection(Vector3 n, Vector3 point) { }

	public void Release() { }

	public void RenderFor(Camera viewer) { }

	private bool Sees(Vector3 at, Vector3 normal) { }

	private void ShowUnseen() { }

	private void Start() { }

	private void Target(int e, Camera viewer) { }

}

