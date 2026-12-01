namespace System.Security.Claims;

public class ClaimsIdentity : T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SemaphoreSlim> <>9__54_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SemaphoreSlim <get_AsyncActiveSemaphore>b__54_0() { }

	}

	private byte[] m_userSerializationData; //Field offset: 0x10
	private List<Claim> m_instanceClaims; //Field offset: 0x18
	private Collection<IEnumerable<Claim>> m_externalClaims; //Field offset: 0x20
	private string m_nameType; //Field offset: 0x28
	private string m_roleType; //Field offset: 0x30
	private string m_version; //Field offset: 0x38
	private ClaimsIdentity m_actor; //Field offset: 0x40
	private string m_authenticationType; //Field offset: 0x48
	private object m_bootstrapContext; //Field offset: 0x50
	private string m_label; //Field offset: 0x58
	private string m_serializedNameType; //Field offset: 0x60
	private string m_serializedRoleType; //Field offset: 0x68
	private string m_serializedClaims; //Field offset: 0x70

	public ClaimsIdentity Actor
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public virtual string AuthenticationType
	{
		 get { } //Length: 8
	}

	public virtual IEnumerable<Claim> Claims
	{
		 get { } //Length: 128
	}

	public virtual string Name
	{
		 get { } //Length: 36
	}

	public string NameClaimType
	{
		 get { } //Length: 8
	}

	public ClaimsIdentity() { }

	public ClaimsIdentity(IEnumerable<Claim> claims) { }

	public ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType) { }

	internal ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType, bool checkAuthType) { }

	protected ClaimsIdentity(ClaimsIdentity other) { }

	protected ClaimsIdentity(SerializationInfo info, StreamingContext context) { }

	public virtual void AddClaim(Claim claim) { }

	public virtual ClaimsIdentity Clone() { }

	private void Deserialize(SerializationInfo info, StreamingContext context, bool useContext) { }

	private void DeserializeClaims(string serializedClaims) { }

	public virtual Claim FindFirst(string type) { }

	public ClaimsIdentity get_Actor() { }

	public virtual string get_AuthenticationType() { }

	public virtual IEnumerable<Claim> get_Claims() { }

	public virtual string get_Name() { }

	public string get_NameClaimType() { }

	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private bool IsCircular(ClaimsIdentity subject) { }

	private void OnDeserializedMethod(StreamingContext context) { }

	private void OnDeserializingMethod(StreamingContext context) { }

	private void OnSerializingMethod(StreamingContext context) { }

	private void SafeAddClaim(Claim claim) { }

	private void SafeAddClaims(IEnumerable<Claim> claims) { }

	private string SerializeClaims() { }

	public void set_Actor(ClaimsIdentity value) { }

}

