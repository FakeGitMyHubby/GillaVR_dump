//Type is in global namespace

public class GillaLivLens : MonoBehaviour, T
{
	private Camera <Cam>k__BackingField; //Field offset: 0x20
	private UniversalAdditionalCameraData <Data>k__BackingField; //Field offset: 0x28

	public Camera Cam
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string CameraId
	{
		 get { } //Length: 64
	}

	public UniversalAdditionalCameraData Data
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GillaLivLens() { }

	public void ActivateCamera(RenderTexture renderTexture) { }

	public static UniversalAdditionalCameraData Configure(Camera cam, bool post) { }

	public void DeactivateCamera() { }

	public Camera get_Cam() { }

	public string get_CameraId() { }

	public UniversalAdditionalCameraData get_Data() { }

	public Camera GetCameraComponent() { }

	public static GillaLivLens Make() { }

	private void OnDestroy() { }

	private void set_Cam(Camera value) { }

	private void set_Data(UniversalAdditionalCameraData value) { }

	public static RenderTexture TargetLike(int width, int height) { }

}

