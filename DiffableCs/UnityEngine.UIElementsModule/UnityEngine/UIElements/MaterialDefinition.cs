namespace UnityEngine.UIElements;

public struct MaterialDefinition : U
{
	private class MaterialProperty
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

		public MaterialProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override Material GetValue(ref MaterialDefinition container) { }

		public override void SetValue(ref MaterialDefinition container, Material value) { }

	}

	[SerializeField]
	private Material m_Material; //Field offset: 0x0
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<MaterialPropertyValue> propertyValues; //Field offset: 0x8

	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal MaterialDefinition(Material m, List<MaterialPropertyValue> propertyValues) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal MaterialDefinition(MaterialDefinition other) { }

	public bool Equals(MaterialDefinition other) { }

	public override bool Equals(object obj) { }

	internal static MaterialDefinition From(UnmanagedMaterialDefinition unmanagedMaterialDefinition) { }

	public static MaterialDefinition FromMaterial(Material m) { }

	public Material get_material() { }

	public override int GetHashCode() { }

	public static bool op_Equality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public static MaterialDefinition op_Implicit(Material m) { }

	public static bool op_Inequality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public void set_material(Material value) { }

	public override string ToString() { }

}

