namespace System.Net.Configuration;

internal sealed class SettingsSectionInternal
{
	private static readonly SettingsSectionInternal instance; //Field offset: 0x0
	internal readonly bool HttpListenerUnescapeRequestUrl; //Field offset: 0x10
	internal readonly IPProtectionLevel IPProtectionLevel; //Field offset: 0x14
	[CompilerGenerated]
	private bool <UseNagleAlgorithm>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Expect100Continue>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <CheckCertificateName>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private int <DnsRefreshTimeout>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <EnableDnsRoundRobin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <CheckCertificateRevocationList>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private EncryptionPolicy <EncryptionPolicy>k__BackingField; //Field offset: 0x24

	internal bool CheckCertificateName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool CheckCertificateRevocationList
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int DnsRefreshTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool EnableDnsRoundRobin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal EncryptionPolicy EncryptionPolicy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool Expect100Continue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool Ipv6Enabled
	{
		 get { } //Length: 8
	}

	internal static SettingsSectionInternal Section
	{
		 get { } //Length: 88
	}

	internal bool UseNagleAlgorithm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static SettingsSectionInternal() { }

	public SettingsSectionInternal() { }

	[CompilerGenerated]
	internal bool get_CheckCertificateName() { }

	[CompilerGenerated]
	internal bool get_CheckCertificateRevocationList() { }

	[CompilerGenerated]
	internal int get_DnsRefreshTimeout() { }

	[CompilerGenerated]
	internal bool get_EnableDnsRoundRobin() { }

	[CompilerGenerated]
	internal EncryptionPolicy get_EncryptionPolicy() { }

	[CompilerGenerated]
	internal bool get_Expect100Continue() { }

	internal bool get_Ipv6Enabled() { }

	internal static SettingsSectionInternal get_Section() { }

	[CompilerGenerated]
	internal bool get_UseNagleAlgorithm() { }

	[CompilerGenerated]
	private void set_CheckCertificateName(bool value) { }

	[CompilerGenerated]
	internal void set_CheckCertificateRevocationList(bool value) { }

	[CompilerGenerated]
	internal void set_DnsRefreshTimeout(int value) { }

	[CompilerGenerated]
	internal void set_EnableDnsRoundRobin(bool value) { }

	[CompilerGenerated]
	private void set_EncryptionPolicy(EncryptionPolicy value) { }

	[CompilerGenerated]
	internal void set_Expect100Continue(bool value) { }

	[CompilerGenerated]
	internal void set_UseNagleAlgorithm(bool value) { }

}

