namespace UnityEngine.UI;

[AddComponentMenu("Layout/Content Size Fitter", 141)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("ContentSizeFitter")]
public class ContentSizeFitter : UIBehaviour, IEnumerable<T>, T
{
	public enum Unit : int
	{
		Centimeters = null,
		Millimeters = null,
		Inches = null,
		Points = null,
		Picas = null,
	}

	[SerializeField]
	protected FitMode m_HorizontalFit; //Field offset: 0x20
	[SerializeField]
	protected FitMode m_VerticalFit; //Field offset: 0x24
	private RectTransform m_Rect; //Field offset: 0x28
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x30

	public FitMode horizontalFit
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private RectTransform rectTransform
	{
		 get { } //Length: 160
	}

	public FitMode verticalFit
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	protected ContentSizeFitter() { }

	public FitMode get_horizontalFit() { }

	private RectTransform get_rectTransform() { }

	public FitMode get_verticalFit() { }

	private void HandleSelfFittingAlongAxis(int axis) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnRectTransformDimensionsChange() { }

	public void set_horizontalFit(FitMode value) { }

	public void set_verticalFit(FitMode value) { }

	protected void SetDirty() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

