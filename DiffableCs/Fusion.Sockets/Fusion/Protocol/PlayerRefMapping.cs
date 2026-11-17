namespace Fusion.Protocol;

internal class PlayerRefMapping : Message
{
	public int ActorId; //Field offset: 0x28
	public int PlayerRef; //Field offset: 0x2C
	public byte[] UniqueId; //Field offset: 0x30

	public PlayerRefMapping() { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

