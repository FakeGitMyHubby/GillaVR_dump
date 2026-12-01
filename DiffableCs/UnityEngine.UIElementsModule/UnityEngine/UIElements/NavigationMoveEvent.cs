namespace UnityEngine.UIElements;

public class NavigationMoveEvent
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ContextualMenuPopulateEvent <.cctor>b__0_0() { }

	}

	public enum Direction : int
	{
		None = null,
		Left = null,
		Up = null,
		Right = null,
		Down = null,
		Next = null,
		Previous = null,
	}

	private Direction <direction>k__BackingField; //Field offset: 0x6C
	private Vector2 <move>k__BackingField; //Field offset: 0x70

	public Direction direction
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private Vector2 move
	{
		 set { } //Length: 8
	}

	private static NavigationMoveEvent() { }

	public NavigationMoveEvent() { }

	internal static Direction DetermineMoveDirection(float x, float y, float deadZone = null) { }

	public Direction get_direction() { }

	internal static NavigationMoveEvent GetPooled(Vector2 moveVector, NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	internal static NavigationMoveEvent GetPooled(Direction direction, NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	private void set_direction(Direction value) { }

	private void set_move(Vector2 value) { }

}

