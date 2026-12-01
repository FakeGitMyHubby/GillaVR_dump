namespace System.Runtime.Remoting.Messaging;

public class ConstructionCall : MethodCall, IDictionary<TValue, TDictionary>, T, IDictionary<V, D>, T
{
	private IActivator _activator; //Field offset: 0x68
	private object[] _activationAttributes; //Field offset: 0x70
	private IList _contextProperties; //Field offset: 0x78
	private Type _activationType; //Field offset: 0x80
	private string _activationTypeName; //Field offset: 0x88
	private bool _isContextOk; //Field offset: 0x90
	private RemotingProxy _sourceProxy; //Field offset: 0x98

	public Type ActivationType
	{
		 get { } //Length: 176
	}

	public string ActivationTypeName
	{
		 get { } //Length: 8
	}

	public IActivator Activator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object[] CallSiteActivationAttributes
	{
		 get { } //Length: 8
	}

	public IList ContextProperties
	{
		 get { } //Length: 112
	}

	internal bool IsContextOk
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override IDictionary Properties
	{
		 get { } //Length: 48
	}

	internal RemotingProxy SourceProxy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ConstructionCall(Type type) { }

	internal ConstructionCall(SerializationInfo info, StreamingContext context) { }

	public Type get_ActivationType() { }

	public string get_ActivationTypeName() { }

	public IActivator get_Activator() { }

	public object[] get_CallSiteActivationAttributes() { }

	public IList get_ContextProperties() { }

	internal bool get_IsContextOk() { }

	public override IDictionary get_Properties() { }

	internal RemotingProxy get_SourceProxy() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal override void InitDictionary() { }

	internal override void InitMethodProperty(string key, object value) { }

	public void set_Activator(IActivator value) { }

	internal void set_IsContextOk(bool value) { }

	internal void set_SourceProxy(RemotingProxy value) { }

	internal void SetActivationAttributes(object[] attributes) { }

}

