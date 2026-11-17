//Type is in global namespace

public class GillaAreas : MonoBehaviour
{
	public const float Near = null; //Field offset: 0x0
	public const float Far = null; //Field offset: 0x0
	private const int Looked = null; //Field offset: 0x0
	private const int LookedAfterJump = null; //Field offset: 0x0
	private const float Jump = null; //Field offset: 0x0
	public float near; //Field offset: 0x20
	public float far; //Field offset: 0x24
	private Renderer[] renderers; //Field offset: 0x28
	private Bounds[] boxes; //Field offset: 0x30
	private bool[] on; //Field offset: 0x38
	private int next; //Field offset: 0x40
	private int jumpLeft; //Field offset: 0x44
	private Vector3 last; //Field offset: 0x48

	public int Count
	{
		 get { } //Length: 24
	}

	public IReadOnlyList<Renderer> Renderers
	{
		 get { } //Length: 8
	}

	public GillaAreas() { }

	private static Vector3 Eyes() { }

	private void Gather(Transform baseRoot) { }

	public int get_Count() { }

	public IReadOnlyList<Renderer> get_Renderers() { }

	private void Look(Vector3 eyes, int count) { }

	public static GillaAreas Make(Transform baseRoot) { }

	public static bool Moves(Transform part) { }

	private void OnDestroy() { }

	public void Settle() { }

	public void ShowAll() { }

	public void Step() { }

	private void Update() { }

}

