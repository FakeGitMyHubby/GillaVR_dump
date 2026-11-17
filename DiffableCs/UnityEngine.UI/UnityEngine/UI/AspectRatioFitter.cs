namespace UnityEngine.UI;

[AddComponentMenu("Layout/Aspect Ratio Fitter", 142)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("AspectRatioFitter")]
public class AspectRatioFitter : UIBehaviour, IEnumerable<TValue>, T
{
	[CompilerGenerated]
	private sealed class <MouseDragOutsideRect>d__196 : IEnumerable<TElement>, T, IEnumerable<T>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PointerEventData eventData; //Field offset: 0x20
		public InputField <>4__this; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <MouseDragOutsideRect>d__196(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private AspectMode m_AspectMode; //Field offset: 0x20
	[SerializeField]
	private float m_AspectRatio; //Field offset: 0x24
	private RectTransform m_Rect; //Field offset: 0x28
	private bool m_DelayedSetDirty; //Field offset: 0x30
	private bool m_DoesParentExist; //Field offset: 0x31
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x32

	public AspectMode aspectMode
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public float aspectRatio
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private RectTransform rectTransform
	{
		 get { } //Length: 160
	}

	protected AspectRatioFitter() { }

	private bool DoesParentExists() { }

	public AspectMode get_aspectMode() { }

	public float get_aspectRatio() { }

	private RectTransform get_rectTransform() { }

	private Vector2 GetParentSize() { }

	private float GetSizeDeltaToProduceSize(float size, int axis) { }

	public bool IsAspectModeValid() { }

	public bool IsComponentValidOnObject() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnRectTransformDimensionsChange() { }

	protected override void OnTransformParentChanged() { }

	public void set_aspectMode(AspectMode value) { }

	public void set_aspectRatio(float value) { }

	protected void SetDirty() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

	protected override void Start() { }

	protected virtual void Update() { }

	private void UpdateRect() { }

}

