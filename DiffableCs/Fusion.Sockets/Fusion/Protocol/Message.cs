namespace Fusion.Protocol;

internal abstract class Message : NativeArray<GPUComponentJaggedUpdate>
{
	private const int CustomDataLength = null; //Field offset: 0x0
	public ProtocolMessageVersion ProtocolVersion; //Field offset: 0x10
	public Version FusionSerializationVersion; //Field offset: 0x18
	private string _customData; //Field offset: 0x20

	public string CustomData
	{
		 get { } //Length: 8
		 set { } //Length: 256
	}

	internal bool HasValidVersion
	{
		 get { } //Length: 128
	}

	public virtual bool IsValid
	{
		 get { } //Length: 4
	}

	public Message(ProtocolMessageVersion protocolMessage = null, Version serializationVersion = null) { }

	public bool CheckCompatibility(ProtocolMessageVersion pluginProtocolVersion, Version pluginVersion, Version sessionSerializationVersion) { }

	public virtual Message Clone() { }

	public string get_CustomData() { }

	internal bool get_HasValidVersion() { }

	public virtual bool get_IsValid() { }

	public void Serialize(BitStream stream) { }

	protected virtual void SerializeProtected(BitStream stream) { }

	public void set_CustomData(string value) { }

	public override string ToString() { }

}

