namespace UnityEngine.UIElements.StyleSheets;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal struct Dimension : T
{
	internal class LayoutLogData
	{
		public LayoutNode node; //Field offset: 0x10
		public LayoutLogEventType eventType; //Field offset: 0x50
		public string message; //Field offset: 0x58

		public LayoutLogData() { }

	}

	public Unit unit; //Field offset: 0x0
	public float value; //Field offset: 0x4

	public Dimension(float value, Unit unit) { }

	public bool Equals(Dimension other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public bool IsAngle() { }

	public bool IsLength() { }

	public bool IsTimeValue() { }

	public static bool op_Equality(Dimension lhs, Dimension rhs) { }

	public Angle ToAngle() { }

	public Length ToLength() { }

	public override string ToString() { }

	public TimeValue ToTime() { }

}

