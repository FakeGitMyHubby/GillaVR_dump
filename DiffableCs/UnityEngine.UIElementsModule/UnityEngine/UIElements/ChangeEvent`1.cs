namespace UnityEngine.UIElements;

[EventCategory(9)]
public class ChangeEvent`1
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MouseCaptureEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private T <previousValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <newValue>k__BackingField; //Field offset: 0x0

	public T newValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public T previousValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	private static ChangeEvent`1() { }

	public ChangeEvent`1() { }

	[CompilerGenerated]
	public T get_newValue() { }

	[CompilerGenerated]
	public T get_previousValue() { }

	public static ChangeEvent<T> GetPooled(T previousValue, T newValue) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_newValue(T value) { }

	[CompilerGenerated]
	protected void set_previousValue(T value) { }

}

