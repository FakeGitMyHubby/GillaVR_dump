namespace UnityEngine.UIElements;

public struct Scale : TValue
{
	private class ValueProperty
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

		public ValueProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override Vector3 GetValue(ref Scale container) { }

		public override void SetValue(ref Scale container, Vector3 value) { }

	}

	[SerializeField]
	private Vector3 m_Scale; //Field offset: 0x0
	[SerializeField]
	private bool m_IsNone; //Field offset: 0xC

	public Vector3 value
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Scale(Vector3 scale) { }

	public bool Equals(Scale other) { }

	public override bool Equals(object obj) { }

	public Vector3 get_value() { }

	public override int GetHashCode() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Scale Initial() { }

	public static Scale None() { }

	public static bool op_Equality(Scale lhs, Scale rhs) { }

	public static bool op_Inequality(Scale lhs, Scale rhs) { }

	public void set_value(Vector3 value) { }

	public override string ToString() { }

}

