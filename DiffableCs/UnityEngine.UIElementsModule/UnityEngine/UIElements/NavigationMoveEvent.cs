namespace UnityEngine.UIElements;

public class NavigationMoveEvent
{
	[CompilerGenerated]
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

	[CompilerGenerated]
	private Direction <direction>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private Vector2 <move>k__BackingField; //Field offset: 0x70

	public Direction direction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private Vector2 move
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static NavigationMoveEvent() { }

	public NavigationMoveEvent() { }

	internal static Direction DetermineMoveDirection(float x, float y, float deadZone = null) { }

	[CompilerGenerated]
	public Direction get_direction() { }

	internal static NavigationMoveEvent GetPooled(Vector2 moveVector, NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal static NavigationMoveEvent GetPooled(Direction direction, NavigationDeviceType deviceType, EventModifiers modifiers = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	[CompilerGenerated]
	private void set_direction(Direction value) { }

	[CompilerGenerated]
	private void set_move(Vector2 value) { }

}

