namespace UnityEngine.UI;

[AddComponentMenu("Event/Graphic Raycaster")]
[RequireComponent(typeof(Canvas))]
[UGUIHelpURL("GraphicRaycaster")]
public class GraphicRaycaster : BaseRaycaster
{
	[CompilerGenerated]
	private sealed class <DelayedDestroyDropdownList>d__75 : T, IEnumerable<TResult>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Dropdown <>4__this; //Field offset: 0x28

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
		public <DelayedDestroyDropdownList>d__75(int <>1__state) { }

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

	public enum BlockingObjects : int
	{
		None = null,
		TwoD = null,
		ThreeD = null,
		All = null,
	}

	protected const int kNoEventMaskSet = null; //Field offset: 0x0
	private static readonly List<Graphic> s_SortedGraphics; //Field offset: 0x0
	[FormerlySerializedAs("ignoreReversedGraphics")]
	[SerializeField]
	private bool m_IgnoreReversedGraphics; //Field offset: 0x28
	[FormerlySerializedAs("blockingObjects")]
	[SerializeField]
	private BlockingObjects m_BlockingObjects; //Field offset: 0x2C
	[SerializeField]
	protected LayerMask m_BlockingMask; //Field offset: 0x30
	private Canvas m_Canvas; //Field offset: 0x38
	private List<Graphic> m_RaycastResults; //Field offset: 0x40

	public LayerMask blockingMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BlockingObjects blockingObjects
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private Canvas canvas
	{
		 get { } //Length: 160
	}

	public override Camera eventCamera
	{
		 get { } //Length: 200
	}

	public bool ignoreReversedGraphics
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override int renderOrderPriority
	{
		 get { } //Length: 84
	}

	public override int sortOrderPriority
	{
		 get { } //Length: 72
	}

	private static GraphicRaycaster() { }

	protected GraphicRaycaster() { }

	public LayerMask get_blockingMask() { }

	public BlockingObjects get_blockingObjects() { }

	private Canvas get_canvas() { }

	public override Camera get_eventCamera() { }

	public bool get_ignoreReversedGraphics() { }

	public override int get_renderOrderPriority() { }

	public override int get_sortOrderPriority() { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results) { }

	public void set_blockingMask(LayerMask value) { }

	public void set_blockingObjects(BlockingObjects value) { }

	public void set_ignoreReversedGraphics(bool value) { }

}

