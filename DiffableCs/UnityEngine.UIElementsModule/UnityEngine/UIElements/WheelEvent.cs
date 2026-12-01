namespace UnityEngine.UIElements;

public class WheelEvent
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ContextClickEvent <.cctor>b__0_0() { }

	}

	private Vector3 <delta>k__BackingField; //Field offset: 0xB8

	public Vector3 delta
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	private static WheelEvent() { }

	public WheelEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public Vector3 get_delta() { }

	public static WheelEvent GetPooled(Event systemEvent) { }

	internal static WheelEvent GetPooled(Vector3 delta, Vector3 mousePosition, EventModifiers modifiers = null) { }

	internal static WheelEvent GetPooled(Vector3 delta, IPointerEvent pointerEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_delta(Vector3 value) { }

}

