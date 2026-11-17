namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
public class PackageManagerResolvePackageAnalytic : PackageManagerBaseAnalytic
{
	public string[] packages; //Field offset: 0x60
	public string[] package_registries; //Field offset: 0x68
	public string[] package_signatures; //Field offset: 0x70
	public string[] package_sources; //Field offset: 0x78
	public string[] package_types; //Field offset: 0x80
	public string[] package_compliance_statuses; //Field offset: 0x88
	public string[] package_signature_errorCodes; //Field offset: 0x90
	public string[] package_publishing_channels; //Field offset: 0x98

	public PackageManagerResolvePackageAnalytic() { }

	[RequiredByNativeCode]
	internal static PackageManagerResolvePackageAnalytic CreatePackageManagerResolvePackageAnalytic() { }

}

