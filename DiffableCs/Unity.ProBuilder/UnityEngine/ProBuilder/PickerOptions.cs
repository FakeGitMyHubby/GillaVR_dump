namespace UnityEngine.ProBuilder;

public struct PickerOptions
{
	private static readonly PickerOptions k_Default; //Field offset: 0x0
	private bool <depthTest>k__BackingField; //Field offset: 0x0
	private RectSelectMode <rectSelectMode>k__BackingField; //Field offset: 0x4

	public static PickerOptions Default
	{
		 get { } //Length: 88
	}

	public bool depthTest
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RectSelectMode rectSelectMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static PickerOptions() { }

	public override bool Equals(object obj) { }

	public bool Equals(PickerOptions other) { }

	public static PickerOptions get_Default() { }

	public bool get_depthTest() { }

	public RectSelectMode get_rectSelectMode() { }

	public override int GetHashCode() { }

	public static bool op_Equality(PickerOptions a, PickerOptions b) { }

	public static bool op_Inequality(PickerOptions a, PickerOptions b) { }

	public void set_depthTest(bool value) { }

	public void set_rectSelectMode(RectSelectMode value) { }

}

