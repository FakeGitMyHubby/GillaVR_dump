//Type is in global namespace

public class GillaPitKill : MonoBehaviour
{
	private const float RoomOver = null; //Field offset: 0x0
	private const float LookEvery = null; //Field offset: 0x0
	private static readonly List<GillaPitKill> live; //Field offset: 0x0
	[Tooltip("Where your eyes mean you've gone in: in this object's parent's space. Its width and depth are the whole room's.")]
	public Bounds pits; //Field offset: 0x20
	private Vector3 outside; //Field offset: 0x38
	private bool wasOutside; //Field offset: 0x44
	private float lookAt; //Field offset: 0x48

	private static GillaPitKill() { }

	public GillaPitKill() { }

	public bool Covers(Vector3 at) { }

	public static bool Fallen(Vector3 at) { }

	public static bool InRoom(Vector3 at) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool Under(Vector3 at) { }

	private void Update() { }

}

