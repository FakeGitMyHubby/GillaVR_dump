namespace Photon.Voice;

public interface IDataReader`1 : PlayFabRequestEvent<AddSharedGroupMembersRequest>
{

	public bool Read(T[] buffer) { }

}

