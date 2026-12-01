namespace Fusion.Statistics;

public class MultilineGraphLegendItem : MonoBehaviour
{
	private Image _swatch; //Field offset: 0x20
	private Image[] _dashedSwatch; //Field offset: 0x28
	private Text _label; //Field offset: 0x30
	private Color _color; //Field offset: 0x38
	private bool _visible; //Field offset: 0x48
	public Action<bool> OnToggled; //Field offset: 0x50

	public MultilineGraphLegendItem() { }

	private Color GetColor() { }

	public void Set(string label, Color color, bool usesDashedSwatch) { }

	public void UI_Clicked() { }

	private void UpdateColors() { }

}

