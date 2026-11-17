namespace Fusion;

[AttributeUsage(128)]
[Conditional("FUSION_UNITY")]
[Conditional("UNITY_EDITOR")]
[Conditional("UNITY_2020_1_OR_NEWER")]
[UnityPropertyAttributeProxy(typeof(ContextMenuItemAttribute))]
public sealed class UnityContextMenuItemAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <order>k__BackingField; //Field offset: 0x10

	public int order
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UnityContextMenuItemAttribute(string function, string name) { }

	[CompilerGenerated]
	public int get_order() { }

	[CompilerGenerated]
	public void set_order(int value) { }

}

