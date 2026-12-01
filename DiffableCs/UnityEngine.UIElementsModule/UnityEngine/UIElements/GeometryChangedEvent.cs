namespace UnityEngine.UIElements;

public class GeometryChangedEvent
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal KeyUpEvent <.cctor>b__0_0() { }

	}

	private Rect <oldRect>k__BackingField; //Field offset: 0x64
	private Rect <newRect>k__BackingField; //Field offset: 0x74
	private int <layoutPass>k__BackingField; //Field offset: 0x84

	internal int layoutPass
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Rect newRect
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	public Rect oldRect
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	private static GeometryChangedEvent() { }

	public GeometryChangedEvent() { }

	internal int get_layoutPass() { }

	public Rect get_newRect() { }

	public Rect get_oldRect() { }

	public static GeometryChangedEvent GetPooled(Rect oldRect, Rect newRect) { }

	protected override void Init() { }

	private void LocalInit() { }

	internal void set_layoutPass(int value) { }

	private void set_newRect(Rect value) { }

	private void set_oldRect(Rect value) { }

}

