namespace System.Data;

internal enum RBTreeError : int
{
	InvalidPageSize = null,
	PagePositionInSlotInUse = null,
	NoFreeSlots = null,
	InvalidStateinInsert = null,
	InvalidNextSizeInDelete = null,
	InvalidStateinDelete = null,
	InvalidNodeSizeinDelete = null,
	InvalidStateinEndDelete = null,
	CannotRotateInvalidsuccessorNodeinDelete = null,
	IndexOutOFRangeinGetNodeByIndex = null,
	RBDeleteFixup = null,
	UnsupportedAccessMethod1 = null,
	UnsupportedAccessMethod2 = null,
	UnsupportedAccessMethodInNonNillRootSubtree = null,
	AttachedNodeWithZerorbTreeNodeId = null,
	CompareNodeInDataRowTree = null,
	CompareSateliteTreeNodeInDataRowTree = null,
	NestedSatelliteTreeEnumerator = null,
}

