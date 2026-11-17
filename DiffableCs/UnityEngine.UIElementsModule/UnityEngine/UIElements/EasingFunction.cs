namespace UnityEngine.UIElements;

public struct EasingFunction : T
{
	private class ModeProperty
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ModeProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override EasingMode GetValue(ref EasingFunction container) { }

		public override void SetValue(ref EasingFunction container, EasingMode value) { }

	}

	private EasingMode m_Mode; //Field offset: 0x0

	public EasingMode mode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EasingFunction(EasingMode mode) { }

	public bool Equals(EasingFunction other) { }

	public override bool Equals(object obj) { }

	public EasingMode get_mode() { }

	public override int GetHashCode() { }

	public static bool op_Equality(EasingFunction lhs, EasingFunction rhs) { }

	public static EasingFunction op_Implicit(EasingMode easingMode) { }

	public void set_mode(EasingMode value) { }

	public override string ToString() { }

}

