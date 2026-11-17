namespace Liv.Lck.UI;

[CreateAssetMenu(fileName = "LckButtonColors", menuName = "LIV/LCK/LCK Button Colors", order = 0)]
public class LckButtonColors : ScriptableObject
{
	public Color NormalColor; //Field offset: 0x18
	public Color HighlightedColor; //Field offset: 0x28
	public Color PressedColor; //Field offset: 0x38
	public Color SelectedColor; //Field offset: 0x48
	public Color DisabledColor; //Field offset: 0x58

	public LckButtonColors() { }

}

