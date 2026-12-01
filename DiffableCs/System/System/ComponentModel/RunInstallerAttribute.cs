namespace System.ComponentModel;

public class RunInstallerAttribute : Attribute
{
	public static readonly RunInstallerAttribute Yes; //Field offset: 0x0
	public static readonly RunInstallerAttribute No; //Field offset: 0x8
	public static readonly RunInstallerAttribute Default; //Field offset: 0x10
	private readonly bool <RunInstaller>k__BackingField; //Field offset: 0x10

	public bool RunInstaller
	{
		 get { } //Length: 8
	}

	private static RunInstallerAttribute() { }

	public RunInstallerAttribute(bool runInstaller) { }

	public override bool Equals(object obj) { }

	public bool get_RunInstaller() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

