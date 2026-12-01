namespace UnityEngine.UIElements;

public class ChangeEvent`1
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MouseCaptureEvent <.cctor>b__0_0() { }

	}

	private T <previousValue>k__BackingField; //Field offset: 0x0
	private T <newValue>k__BackingField; //Field offset: 0x0

	public T newValue
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public T previousValue
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	private static ChangeEvent`1() { }

	public ChangeEvent`1() { }

	public T get_newValue() { }

	public T get_previousValue() { }

	public static ChangeEvent<T> GetPooled(T previousValue, T newValue) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected void set_newValue(T value) { }

	protected void set_previousValue(T value) { }

}

