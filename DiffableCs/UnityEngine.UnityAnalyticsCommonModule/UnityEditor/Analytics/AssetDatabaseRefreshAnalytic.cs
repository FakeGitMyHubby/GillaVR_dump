namespace UnityEditor.Analytics;

public class AssetDatabaseRefreshAnalytic : AnalyticsEventBase
{
	public bool isV2; //Field offset: 0x2C
	public long Imports_Imported; //Field offset: 0x30
	public long Imports_ImportedInProcess; //Field offset: 0x38
	public long Imports_ImportedOutOfProcess; //Field offset: 0x40
	public long Imports_Refresh; //Field offset: 0x48
	public long Imports_DomainReload; //Field offset: 0x50
	public long CacheServer_MetadataRequested; //Field offset: 0x58
	public long CacheServer_MetadataDownloaded; //Field offset: 0x60
	public long CacheServer_MetadataFailedToDownload; //Field offset: 0x68
	public long CacheServer_MetadataUploaded; //Field offset: 0x70
	public long CacheServer_ArtifactsFailedToUpload; //Field offset: 0x78
	public long CacheServer_MetadataVersionsDownloaded; //Field offset: 0x80
	public long CacheServer_MetadataMatched; //Field offset: 0x88
	public long CacheServer_ArtifactsDownloaded; //Field offset: 0x90
	public long CacheServer_ArtifactFilesDownloaded; //Field offset: 0x98
	public long CacheServer_ArtifactFilesFailedToDownload; //Field offset: 0xA0
	public long CacheServer_ArtifactsUploaded; //Field offset: 0xA8
	public long CacheServer_ArtifactFilesUploaded; //Field offset: 0xB0
	public long CacheServer_ArtifactFilesFailedToUpload; //Field offset: 0xB8
	public long CacheServer_Connects; //Field offset: 0xC0
	public long CacheServer_Disconnects; //Field offset: 0xC8

	public AssetDatabaseRefreshAnalytic() { }

	internal static AssetDatabaseRefreshAnalytic CreateAssetDatabaseRefreshAnalytic() { }

}

