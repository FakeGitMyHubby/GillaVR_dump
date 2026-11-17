namespace System;

[ComVisible(True)]
public sealed class LocalDataStoreSlot
{
	private LocalDataStoreMgr m_mgr; //Field offset: 0x10
	private int m_slot; //Field offset: 0x18
	private long m_cookie; //Field offset: 0x20

	internal long Cookie
	{
		 get { } //Length: 8
	}

	internal LocalDataStoreMgr Manager
	{
		 get { } //Length: 8
	}

	internal int Slot
	{
		 get { } //Length: 8
	}

	internal LocalDataStoreSlot(LocalDataStoreMgr mgr, int slot, long cookie) { }

	protected override void Finalize() { }

	internal long get_Cookie() { }

	internal LocalDataStoreMgr get_Manager() { }

	internal int get_Slot() { }

}

