namespace System.ComponentModel;

[AttributeUsage(4)]
public class InstallerTypeAttribute : Attribute
{
	private string _typeName; //Field offset: 0x10

	public virtual Type InstallerType
	{
		 get { } //Length: 100
	}

	public InstallerTypeAttribute(Type installerType) { }

	public InstallerTypeAttribute(string typeName) { }

	public override bool Equals(object obj) { }

	public virtual Type get_InstallerType() { }

	public override int GetHashCode() { }

}

