namespace UnityEngine.UIElements;

[EventCategory(7)]
public class GeometryChangedEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal KeyUpEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private Rect <oldRect>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Rect <newRect>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private int <layoutPass>k__BackingField; //Field offset: 0x84

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int layoutPass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Rect newRect
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public Rect oldRect
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private static GeometryChangedEvent() { }

	public GeometryChangedEvent() { }

	[CompilerGenerated]
	internal int get_layoutPass() { }

	[CompilerGenerated]
	public Rect get_newRect() { }

	[CompilerGenerated]
	public Rect get_oldRect() { }

	public static GeometryChangedEvent GetPooled(Rect oldRect, Rect newRect) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	internal void set_layoutPass(int value) { }

	[CompilerGenerated]
	private void set_newRect(Rect value) { }

	[CompilerGenerated]
	private void set_oldRect(Rect value) { }

}

