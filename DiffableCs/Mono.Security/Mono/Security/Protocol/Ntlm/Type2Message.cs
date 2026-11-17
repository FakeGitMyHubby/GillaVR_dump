namespace Mono.Security.Protocol.Ntlm;

public class Type2Message : MessageBase
{
	private byte[] _nonce; //Field offset: 0x18
	private string _targetName; //Field offset: 0x20
	private byte[] _targetInfo; //Field offset: 0x28

	public byte[] Nonce
	{
		 get { } //Length: 120
	}

	public byte[] TargetInfo
	{
		 get { } //Length: 120
	}

	public string TargetName
	{
		 get { } //Length: 8
	}

	public Type2Message(byte[] message) { }

	protected override void Decode(byte[] message) { }

	protected override void Finalize() { }

	public byte[] get_Nonce() { }

	public byte[] get_TargetInfo() { }

	public string get_TargetName() { }

	public override byte[] GetBytes() { }

}

