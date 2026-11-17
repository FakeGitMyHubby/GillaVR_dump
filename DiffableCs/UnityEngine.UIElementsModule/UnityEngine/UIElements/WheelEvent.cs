namespace UnityEngine.UIElements;

public class WheelEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ContextClickEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private Vector3 <delta>k__BackingField; //Field offset: 0xB8

	public Vector3 delta
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private static WheelEvent() { }

	public WheelEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	public Vector3 get_delta() { }

	public static WheelEvent GetPooled(Event systemEvent) { }

	internal static WheelEvent GetPooled(Vector3 delta, Vector3 mousePosition, EventModifiers modifiers = null) { }

	internal static WheelEvent GetPooled(Vector3 delta, IPointerEvent pointerEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_delta(Vector3 value) { }

}

