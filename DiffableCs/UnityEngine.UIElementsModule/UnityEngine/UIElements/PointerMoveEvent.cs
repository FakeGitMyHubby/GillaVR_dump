namespace UnityEngine.UIElements;

[EventCategory(2)]
public sealed class PointerMoveEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerDownEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private bool <isHandledByDraggable>k__BackingField; //Field offset: 0x114

	internal bool isHandledByDraggable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static PointerMoveEvent() { }

	public PointerMoveEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	internal bool get_isHandledByDraggable() { }

	internal override IMouseEvent GetPooledCompatibilityMouseEvent() { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	[CompilerGenerated]
	internal void set_isHandledByDraggable(bool value) { }

}

