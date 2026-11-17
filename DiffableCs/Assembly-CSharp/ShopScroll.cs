//Type is in global namespace

[RequireComponent(typeof(Renderer))]
public class ShopScroll : MonoBehaviour
{
	private static readonly int BaseMapST; //Field offset: 0x0
	[Tooltip("How fast the texture goes up it (its height a second).")]
	public float speed; //Field offset: 0x20
	[Tooltip("How fast it goes along it, round a band (its width a second).")]
	public float sideways; //Field offset: 0x24
	private Renderer r; //Field offset: 0x28
	private MaterialPropertyBlock block; //Field offset: 0x30
	private Vector4 st; //Field offset: 0x38

	private static ShopScroll() { }

	public ShopScroll() { }

	private void Start() { }

	private void Update() { }

}

