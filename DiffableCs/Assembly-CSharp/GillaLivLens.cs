//Type is in global namespace

[DisallowMultipleComponent]
public class GillaLivLens : MonoBehaviour, T
{
	public const string Id = null; //Field offset: 0x0
	[CompilerGenerated]
	private Camera <Cam>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private UniversalAdditionalCameraData <Data>k__BackingField; //Field offset: 0x28

	public Camera Cam
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string CameraId
	{
		 get { } //Length: 64
	}

	public UniversalAdditionalCameraData Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GillaLivLens() { }

	public void ActivateCamera(RenderTexture renderTexture) { }

	public static UniversalAdditionalCameraData Configure(Camera cam, bool post) { }

	public void DeactivateCamera() { }

	[CompilerGenerated]
	public Camera get_Cam() { }

	public string get_CameraId() { }

	[CompilerGenerated]
	public UniversalAdditionalCameraData get_Data() { }

	public Camera GetCameraComponent() { }

	public static GillaLivLens Make() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_Cam(Camera value) { }

	[CompilerGenerated]
	private void set_Data(UniversalAdditionalCameraData value) { }

	public static RenderTexture TargetLike(int width, int height) { }

}

