namespace System.Net.Configuration;

internal sealed class SettingsSectionInternal
{
	private static readonly SettingsSectionInternal instance; //Field offset: 0x0
	internal readonly bool HttpListenerUnescapeRequestUrl; //Field offset: 0x10
	internal readonly IPProtectionLevel IPProtectionLevel; //Field offset: 0x14
	private bool <UseNagleAlgorithm>k__BackingField; //Field offset: 0x18
	private bool <Expect100Continue>k__BackingField; //Field offset: 0x19
	private bool <CheckCertificateName>k__BackingField; //Field offset: 0x1A
	private int <DnsRefreshTimeout>k__BackingField; //Field offset: 0x1C
	private bool <EnableDnsRoundRobin>k__BackingField; //Field offset: 0x20
	private bool <CheckCertificateRevocationList>k__BackingField; //Field offset: 0x21
	private EncryptionPolicy <EncryptionPolicy>k__BackingField; //Field offset: 0x24

	internal bool CheckCertificateName
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal bool CheckCertificateRevocationList
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int DnsRefreshTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool EnableDnsRoundRobin
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal EncryptionPolicy EncryptionPolicy
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal bool Expect100Continue
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static SettingsSectionInternal() { }

	public SettingsSectionInternal() { }

	internal bool get_CheckCertificateName() { }

	internal bool get_CheckCertificateRevocationList() { }

	internal int get_DnsRefreshTimeout() { }

	internal bool get_EnableDnsRoundRobin() { }

	internal EncryptionPolicy get_EncryptionPolicy() { }

	internal bool get_Expect100Continue() { }

	internal bool get_Ipv6Enabled() { }

	internal static SettingsSectionInternal get_Section() { }

	internal bool get_UseNagleAlgorithm() { }

	private void set_CheckCertificateName(bool value) { }

	internal void set_CheckCertificateRevocationList(bool value) { }

	internal void set_DnsRefreshTimeout(int value) { }

	internal void set_EnableDnsRoundRobin(bool value) { }

	private void set_EncryptionPolicy(EncryptionPolicy value) { }

	internal void set_Expect100Continue(bool value) { }

	internal void set_UseNagleAlgorithm(bool value) { }

}

