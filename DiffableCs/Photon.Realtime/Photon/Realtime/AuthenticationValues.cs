namespace Photon.Realtime;

public class AuthenticationValues
{
	private CustomAuthenticationType authType; //Field offset: 0x10
	private string <AuthGetParameters>k__BackingField; //Field offset: 0x18
	private object <AuthPostData>k__BackingField; //Field offset: 0x20
	private object <Token>k__BackingField; //Field offset: 0x28
	private string <UserId>k__BackingField; //Field offset: 0x30

	public string AuthGetParameters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object AuthPostData
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public CustomAuthenticationType AuthType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected internal object Token
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AuthenticationValues(string userId) { }

	public AuthenticationValues() { }

	public virtual void AddAuthParameter(string key, string value) { }

	public virtual bool AreValid() { }

	public bool AuthGetParametersContain(string[] keys) { }

	public AuthenticationValues CopyTo(AuthenticationValues copy) { }

	public string get_AuthGetParameters() { }

	public object get_AuthPostData() { }

	public CustomAuthenticationType get_AuthType() { }

	protected internal object get_Token() { }

	public string get_UserId() { }

	public void set_AuthGetParameters(string value) { }

	private void set_AuthPostData(object value) { }

	public void set_AuthType(CustomAuthenticationType value) { }

	protected internal void set_Token(object value) { }

	public void set_UserId(string value) { }

	public virtual void SetAuthPostData(string stringData) { }

	public virtual void SetAuthPostData(byte[] byteData) { }

	public virtual void SetAuthPostData(Dictionary<string, object> dictData) { }

	public override string ToString() { }

}

