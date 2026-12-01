namespace SouthPointe.Serialization.MessagePack;

public interface IExtTypeHandler : PlayFabRequestEvent<LinkSteamAccountRequest>
{

	public sbyte ExtType
	{
		 get { } //Length: 0
	}

	public sbyte get_ExtType() { }

	public object ReadExt(uint length, FormatReader reader) { }

}

