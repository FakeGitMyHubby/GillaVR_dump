namespace Photon.Realtime;

public class AuthenticationValues
{
	private CustomAuthenticationType authType; //Field offset: 0x10
	[CompilerGenerated]
	private string <AuthGetParameters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <AuthPostData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <Token>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x30

	public string AuthGetParameters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public object AuthPostData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CustomAuthenticationType AuthType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected internal object Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AuthenticationValues(string userId) { }

	public AuthenticationValues() { }

	public virtual void AddAuthParameter(string key, string value) { }

	public virtual bool AreValid() { }

	public bool AuthGetParametersContain(string[] keys) { }

	public AuthenticationValues CopyTo(AuthenticationValues copy) { }

	[CompilerGenerated]
	public string get_AuthGetParameters() { }

	[CompilerGenerated]
	public object get_AuthPostData() { }

	public CustomAuthenticationType get_AuthType() { }

	[CompilerGenerated]
	protected internal object get_Token() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	public void set_AuthGetParameters(string value) { }

	[CompilerGenerated]
	private void set_AuthPostData(object value) { }

	public void set_AuthType(CustomAuthenticationType value) { }

	[CompilerGenerated]
	protected internal void set_Token(object value) { }

	[CompilerGenerated]
	public void set_UserId(string value) { }

	public virtual void SetAuthPostData(string stringData) { }

	public virtual void SetAuthPostData(byte[] byteData) { }

	public virtual void SetAuthPostData(Dictionary<string, object> dictData) { }

	public override string ToString() { }

}

