//Type is in global namespace

public class CosmeticSkin : MonoBehaviour
{
	public static readonly int FurColor; //Field offset: 0x0
	[Tooltip("The body's look: replaces the ape's fur material on every piece of the body.")]
	public Material body; //Field offset: 0x20
	[Tooltip("Takes the wearer's fur colour (its _FurColor) where its texture's alpha says: the Dragon's scales.")]
	public bool furTint; //Field offset: 0x28
	[Tooltip("The eyes' look (none: the ape's own, or the eye cosmetic).")]
	public Material eyes; //Field offset: 0x30
	[Tooltip("What sprays out of a torn part instead of blood (none: blood).")]
	public Material blood; //Field offset: 0x38
	[Tooltip("Only the body pieces whose names have one of these in them (Torso, Arm, Head); none: every piece.")]
	public string[] pieces; //Field offset: 0x40
	[Tooltip("A suit worn over the body, as Lethal Ape Redux's VIP suit: a mesh over each body piece it covers (made from that piece: the same bones), drawn on it in Suit Material. The fur under it stays as it is.")]
	public Mesh[] suitMeshes; //Field offset: 0x48
	[Tooltip("Which body piece each suit mesh goes over (its renderer's name: Gilla_Torso, Gilla_ArmL...).")]
	public string[] suitPieces; //Field offset: 0x50
	public Material suitMaterial; //Field offset: 0x58
	[Tooltip("Worn with the suit over the torso piece, bent with it on its bones (its weights the suit's own where it lies): the VIP's jacket front, its first part in Suit Material (the lapels), its second in Suit Cloth (the shirt, its collar, the buttons, the pocket square). Not on your first-person body (your eyes are inside the suit's neck), nor on a body left behind.")]
	public Mesh suitTrim; //Field offset: 0x60
	public Material suitCloth; //Field offset: 0x68

	private static CosmeticSkin() { }

	public CosmeticSkin() { }

	public bool Covers(Renderer r) { }

}

