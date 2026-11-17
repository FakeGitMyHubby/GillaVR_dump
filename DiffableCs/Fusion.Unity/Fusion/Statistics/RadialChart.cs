namespace Fusion.Statistics;

public class RadialChart : MonoBehaviour
{
	[SerializeField]
	protected Image _sourceImage; //Field offset: 0x20
	[SerializeField]
	protected Text _titleText; //Field offset: 0x28
	[SerializeField]
	protected Text _percentText; //Field offset: 0x30
	private int _fillShaderPropertyID; //Field offset: 0x38
	private float _value; //Field offset: 0x3C
	private float _maxValue; //Field offset: 0x40
	private Material _material; //Field offset: 0x48

	public string Title
	{
		 get { } //Length: 28
		 set { } //Length: 156
	}

	public RadialChart() { }

	public string get_Title() { }

	public void RefreshDisplay() { }

	public void set_Title(string value) { }

	protected void SetShaderValues(float value, float totalValue) { }

	public void Setup(string title) { }

	public void SetValue(float value, float maxValue) { }

}

