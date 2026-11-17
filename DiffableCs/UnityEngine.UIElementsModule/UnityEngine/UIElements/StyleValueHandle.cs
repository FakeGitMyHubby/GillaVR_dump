namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal struct StyleValueHandle : T
{
	[SerializeField]
	private StyleValueType m_ValueType; //Field offset: 0x0
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int valueIndex; //Field offset: 0x4

	public StyleValueType valueType
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueHandle(int valueIndex, StyleValueType valueType) { }

	public bool Equals(StyleValueHandle other) { }

	public override bool Equals(object obj) { }

	public StyleValueType get_valueType() { }

	public override int GetHashCode() { }

	public bool IsVarFunction() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_valueType(StyleValueType value) { }

}

