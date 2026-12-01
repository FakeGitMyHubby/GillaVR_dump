//Type is in global namespace

public class MonsterDread : MonoBehaviour
{
	private static readonly int DensityId; //Field offset: 0x0
	public float far; //Field offset: 0x20
	public float near; //Field offset: 0x24
	public float position; //Field offset: 0x28
	public float rotation; //Field offset: 0x2C
	public float frequency; //Field offset: 0x30
	public float overlayFar; //Field offset: 0x34
	private Vector3 offPos; //Field offset: 0x38
	private Quaternion offRot; //Field offset: 0x44
	private float dread; //Field offset: 0x54
	private float border; //Field offset: 0x58
	private Renderer overlay; //Field offset: 0x60
	private Material overlayMat; //Field offset: 0x68
	private Volume post; //Field offset: 0x70
	private UniversalAdditionalCameraData camData; //Field offset: 0x78
	private bool camLooked; //Field offset: 0x80

	private static MonsterDread() { }

	public MonsterDread() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void PostProcessing(bool on) { }

	private void Shake() { }

	public static bool ShutOut(Vector3 you, Vector3 monster) { }

	private void Start() { }

	private void Undo() { }

	private void Update() { }

}

