namespace UnityEngine.UIElements;

internal class NavigateFocusRing : T
{
	[CompilerGenerated]
	private sealed class <>c__37`1
	{
		public static readonly <>c__37<TArg> <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"evtFactory", "delta", "arg"})]
		public static Func<Vector3, ValueTuple<Func<Vector3, Vector3, TArg, EventBase>, Vector3, TArg>, EventBase> <>9__37_0; //Field offset: 0x0

		private static <>c__37`1() { }

		public <>c__37`1() { }

		internal EventBase <SendPositionBasedEvent>b__37_0(Vector3 p, ValueTuple<Func<Vector3, Vector3, TArg, EventBase>, Vector3, TArg> t) { }

	}

	public class ChangeDirection : FocusChangeDirection
	{

		public ChangeDirection(int i) { }

	}

	public static readonly ChangeDirection Left; //Field offset: 0x0
	public static readonly ChangeDirection Right; //Field offset: 0x8
	public static readonly ChangeDirection Up; //Field offset: 0x10
	public static readonly ChangeDirection Down; //Field offset: 0x18
	public static readonly FocusChangeDirection Next; //Field offset: 0x20
	public static readonly FocusChangeDirection Previous; //Field offset: 0x28
	private readonly VisualElement m_Root; //Field offset: 0x10
	private readonly VisualElementFocusRing m_Ring; //Field offset: 0x18

	private FocusController focusController
	{
		 get { } //Length: 32
	}

	private static NavigateFocusRing() { }

	public NavigateFocusRing(VisualElement root) { }

	private FocusController get_focusController() { }

	public FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e) { }

	public virtual Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction) { }

	private Focusable GetNextFocusable2D(Focusable currentFocusable, ChangeDirection direction, VisualElement root) { }

	private static bool IsActive(VisualElement v) { }

	private static bool IsNavigable(Focusable focusable) { }

	private bool IsWorldSpaceNavigationValid(Focusable currentFocusable, out IPanelComponent panelComponent) { }

}

