//Type is in global namespace

public class CosmeticSkin : MonoBehaviour
{
	public static readonly int FurColor; //Field offset: 0x0
	public Material body; //Field offset: 0x20
	public bool furTint; //Field offset: 0x28
	public Material eyes; //Field offset: 0x30
	public Material blood; //Field offset: 0x38
	public string[] pieces; //Field offset: 0x40
	public Mesh[] suitMeshes; //Field offset: 0x48
	public string[] suitPieces; //Field offset: 0x50
	public Material suitMaterial; //Field offset: 0x58
	public Mesh suitTrim; //Field offset: 0x60
	public Material suitCloth; //Field offset: 0x68
	private readonly Dictionary<Renderer, bool> covered; //Field offset: 0x70

	private static CosmeticSkin() { }

	public CosmeticSkin() { }

	public bool Covers(Renderer r) { }

}

