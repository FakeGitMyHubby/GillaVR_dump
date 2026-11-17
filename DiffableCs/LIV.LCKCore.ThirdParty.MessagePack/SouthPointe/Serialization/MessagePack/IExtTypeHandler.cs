namespace SouthPointe.Serialization.MessagePack;

public interface IExtTypeHandler : T
{

	public sbyte ExtType
	{
		 get { } //Length: 0
	}

	public sbyte get_ExtType() { }

	public object ReadExt(uint length, FormatReader reader) { }

}

