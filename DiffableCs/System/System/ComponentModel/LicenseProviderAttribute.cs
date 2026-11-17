namespace System.ComponentModel;

[AttributeUsage(4, AllowMultiple = False, Inherited = False)]
public sealed class LicenseProviderAttribute : Attribute
{
	public static readonly LicenseProviderAttribute Default; //Field offset: 0x0
	private Type _licenseProviderType; //Field offset: 0x10
	private string _licenseProviderName; //Field offset: 0x18

	public Type LicenseProvider
	{
		 get { } //Length: 180
	}

	public override object TypeId
	{
		 get { } //Length: 152
	}

	private static LicenseProviderAttribute() { }

	public LicenseProviderAttribute() { }

	public LicenseProviderAttribute(string typeName) { }

	public LicenseProviderAttribute(Type type) { }

	public override bool Equals(object value) { }

	public Type get_LicenseProvider() { }

	public override object get_TypeId() { }

	public override int GetHashCode() { }

}

