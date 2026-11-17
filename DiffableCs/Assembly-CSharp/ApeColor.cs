//Type is in global namespace

public class ApeColor : MonoBehaviour
{
	private static Color32[] source; //Field offset: 0x0
	private static Texture2D sourceTex; //Field offset: 0x8
	private static readonly List<Material> now; //Field offset: 0x10
	private static readonly HashSet<ValueTuple<int, int>> told; //Field offset: 0x18
	public Renderer body; //Field offset: 0x20
	[Tooltip("The other body pieces (dismemberment parts): they share the same coloured material.")]
	public Renderer[] parts; //Field offset: 0x28
	public int materialIndex; //Field offset: 0x30
	public Texture2D tintTexture; //Field offset: 0x38
	public Color furColor; //Field offset: 0x40
	private Texture2D tex; //Field offset: 0x50
	private Material mat; //Field offset: 0x58
	private Renderer[] kept; //Field offset: 0x60
	private Material[][] madeWith; //Field offset: 0x68

	private static ApeColor() { }

	public ApeColor() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	private void LateUpdate() { }

	private void MakeMaterial() { }

	private void OnDestroy() { }

	public void SetColor(Color c) { }

	public void SetColorCode(int r, int g, int b) { }

	public bool SetColorHex(string hex) { }

	private void Start() { }

}

