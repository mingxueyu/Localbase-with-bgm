// Auto-generated constants from C# enums

// Bakabase.Abstractions.Components.Tasks.BTaskDuplicateIdHandling
export const BTaskDuplicateIdHandling_Reject = 1;
export const BTaskDuplicateIdHandling_Ignore = 2;
export const BTaskDuplicateIdHandling_Replace = 3;

// Bakabase.Abstractions.Components.Tasks.BTaskResourceType
export const BTaskResourceType_FileSystemEntry = 1;
export const BTaskResourceType_Resource = 2;
export const BTaskResourceType_Any = 1000;

// Bakabase.Abstractions.Components.Tasks.BTaskType
export const BTaskType_Decompress = 1;
export const BTaskType_MoveFiles = 2;
export const BTaskType_MoveResources = 3;
export const BTaskType_CopyFiles = 4;
export const BTaskType_Download = 5;
export const BTaskType_Any = 1000;

// Bakabase.Abstractions.Components.TextProcessing.TextProcessingOperation
export const TextProcessingOperation_Delete = 1;
export const TextProcessingOperation_SetWithFixedValue = 2;
export const TextProcessingOperation_AddToStart = 3;
export const TextProcessingOperation_AddToEnd = 4;
export const TextProcessingOperation_AddToAnyPosition = 5;
export const TextProcessingOperation_RemoveFromStart = 6;
export const TextProcessingOperation_RemoveFromEnd = 7;
export const TextProcessingOperation_RemoveFromAnyPosition = 8;
export const TextProcessingOperation_ReplaceFromStart = 9;
export const TextProcessingOperation_ReplaceFromEnd = 10;
export const TextProcessingOperation_ReplaceFromAnyPosition = 11;
export const TextProcessingOperation_ReplaceWithRegex = 12;

// Bakabase.Abstractions.Models.Domain.Constants.AppNotificationBehavior
export const AppNotificationBehavior_AutoDismiss = 0;
export const AppNotificationBehavior_Persistent = 1;

// Bakabase.Abstractions.Models.Domain.Constants.AppNotificationSeverity
export const AppNotificationSeverity_Info = 0;
export const AppNotificationSeverity_Success = 1;
export const AppNotificationSeverity_Warning = 2;
export const AppNotificationSeverity_Error = 3;

// Bakabase.Abstractions.Models.Domain.Constants.BTaskDependencyFailurePolicy
export const BTaskDependencyFailurePolicy_Wait = 1;
export const BTaskDependencyFailurePolicy_Skip = 2;
export const BTaskDependencyFailurePolicy_Fail = 3;

// Bakabase.Abstractions.Models.Domain.Constants.BTaskLevel
export const BTaskLevel_Default = 1;
export const BTaskLevel_Critical = 2;

// Bakabase.Abstractions.Models.Domain.Constants.BTaskStatus
export const BTaskStatus_NotStarted = 1;
export const BTaskStatus_Running = 2;
export const BTaskStatus_Paused = 3;
export const BTaskStatus_Error = 4;
export const BTaskStatus_Completed = 5;
export const BTaskStatus_Cancelled = 6;
export const BTaskStatus_Cancelling = 7;
export const BTaskStatus_Pausing = 8;
export const BTaskStatus_Resuming = 9;

// Bakabase.Abstractions.Models.Domain.Constants.DataOrigin
export const DataOrigin_Manual = 1;
export const DataOrigin_FileSystem = 2;
export const DataOrigin_Steam = 3;
export const DataOrigin_DLsite = 4;
export const DataOrigin_ExHentai = 5;
export const DataOrigin_Bangumi = 6;

// Bakabase.Abstractions.Models.Domain.Constants.DataStatus
export const DataStatus_NotStarted = 1;
export const DataStatus_Ready = 2;
export const DataStatus_Failed = 3;

// Bakabase.Abstractions.Models.Domain.Constants.EnhancementRecordStatus
export const EnhancementRecordStatus_ContextCreated = 1;
export const EnhancementRecordStatus_ContextApplied = 2;

// Bakabase.Abstractions.Models.Domain.Constants.FileExtensionGroup
export const FileExtensionGroup_Image = 1;
export const FileExtensionGroup_Audio = 2;
export const FileExtensionGroup_Video = 3;
export const FileExtensionGroup_Document = 4;
export const FileExtensionGroup_Application = 5;
export const FileExtensionGroup_Archive = 6;

// Bakabase.Abstractions.Models.Domain.Constants.FilterDisplayMode
export const FilterDisplayMode_Simple = 1;
export const FilterDisplayMode_Advanced = 2;

// Bakabase.Abstractions.Models.Domain.Constants.InitializationContentType
export const InitializationContentType_NotAcceptTerms = 1;
export const InitializationContentType_NeedRestart = 2;

// Bakabase.Abstractions.Models.Domain.Constants.InternalProperty
export const InternalProperty_RootPath = 1;
export const InternalProperty_ParentResource = 2;
export const InternalProperty_Resource = 3;
export const InternalProperty_Filename = 15;
export const InternalProperty_DirectoryPath = 16;
export const InternalProperty_CreatedAt = 17;
export const InternalProperty_FileCreatedAt = 18;
export const InternalProperty_FileModifiedAt = 19;
export const InternalProperty_PlayedAt = 23;
export const InternalProperty_MediaLibraryV2 = 24;
export const InternalProperty_MediaLibraryV2Multi = 25;
export const InternalProperty_Source = 26;
export const InternalProperty_HealthScore = 28;

// Bakabase.Abstractions.Models.Domain.Constants.MediaLibraryTemplateAdditionalItem
export const MediaLibraryTemplateAdditionalItem_None = 0;
export const MediaLibraryTemplateAdditionalItem_ChildTemplate = 1;

// Bakabase.Abstractions.Models.Domain.Constants.MediaLibraryV2AdditionalItem
export const MediaLibraryV2AdditionalItem_None = 0;
export const MediaLibraryV2AdditionalItem_Template = 1;

// Bakabase.Abstractions.Models.Domain.Constants.PathFilterFsType
export const PathFilterFsType_File = 1;
export const PathFilterFsType_Directory = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PathMarkAdditionalItem
export const PathMarkAdditionalItem_None = 0;
export const PathMarkAdditionalItem_Property = 1;
export const PathMarkAdditionalItem_MediaLibrary = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PathMarkApplyScope
export const PathMarkApplyScope_MatchedOnly = 1;
export const PathMarkApplyScope_MatchedAndSubdirectories = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PathMarkSyncStatus
export const PathMarkSyncStatus_Pending = 0;
export const PathMarkSyncStatus_Syncing = 1;
export const PathMarkSyncStatus_Synced = 2;
export const PathMarkSyncStatus_Failed = 3;
export const PathMarkSyncStatus_PendingDelete = 4;

// Bakabase.Abstractions.Models.Domain.Constants.PathMarkType
export const PathMarkType_Resource = 1;
export const PathMarkType_Property = 2;
export const PathMarkType_MediaLibrary = 3;

// Bakabase.Abstractions.Models.Domain.Constants.PathMatchMode
export const PathMatchMode_Layer = 1;
export const PathMatchMode_Regex = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PathPositioner
export const PathPositioner_Layer = 1;
export const PathPositioner_Regex = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PathPropertyExtractorBasePathType
export const PathPropertyExtractorBasePathType_MediaLibrary = 1;
export const PathPropertyExtractorBasePathType_Resource = 2;

// Bakabase.Abstractions.Models.Domain.Constants.PropertyPool
export const PropertyPool_Internal = 1;
export const PropertyPool_Reserved = 2;
export const PropertyPool_Custom = 4;
export const PropertyPool_All = 7;

// Bakabase.Abstractions.Models.Domain.Constants.PropertyType
export const PropertyType_SingleLineText = 1;
export const PropertyType_MultilineText = 2;
export const PropertyType_SingleChoice = 3;
export const PropertyType_MultipleChoice = 4;
export const PropertyType_Number = 5;
export const PropertyType_Percentage = 6;
export const PropertyType_Rating = 7;
export const PropertyType_Boolean = 8;
export const PropertyType_Link = 9;
export const PropertyType_Attachment = 10;
export const PropertyType_Date = 11;
export const PropertyType_DateTime = 12;
export const PropertyType_Time = 13;
export const PropertyType_Formula = 14;
export const PropertyType_Multilevel = 15;
export const PropertyType_Tags = 16;

// Bakabase.Abstractions.Models.Domain.Constants.PropertyValueScope
export const PropertyValueScope_Manual = 0;
export const PropertyValueScope_Synchronization = 1;
export const PropertyValueScope_Bakabase = 1000;
export const PropertyValueScope_ExHentai = 1001;
export const PropertyValueScope_Bangumi = 1002;
export const PropertyValueScope_DLsite = 1003;
export const PropertyValueScope_Regex = 1004;
export const PropertyValueScope_Kodi = 1005;
export const PropertyValueScope_Tmdb = 1006;
export const PropertyValueScope_Av = 1007;
export const PropertyValueScope_Ai = 1008;
export const PropertyValueScope_Steam = 1009;

// Bakabase.Abstractions.Models.Domain.Constants.PropertyValueType
export const PropertyValueType_Fixed = 1;
export const PropertyValueType_Dynamic = 2;

// Bakabase.Abstractions.Models.Domain.Constants.ReservedProperty
export const ReservedProperty_Introduction = 12;
export const ReservedProperty_Rating = 13;
export const ReservedProperty_Cover = 22;
export const ReservedProperty_Name = 27;
export const ReservedProperty_BangumiSubjectId = 29;
export const ReservedProperty_BangumiSubjectType = 30;
export const ReservedProperty_EpisodeCount = 31;
export const ReservedProperty_AirDate = 32;

// Bakabase.Abstractions.Models.Domain.Constants.ResourceCacheType
export const ResourceCacheType_Covers = 1;
export const ResourceCacheType_PlayableFiles = 2;
export const ResourceCacheType_ResourceMarkers = 4;

// Bakabase.Abstractions.Models.Domain.Constants.ResourceDataType
export const ResourceDataType_Cover = 1;
export const ResourceDataType_PlayableItem = 2;
export const ResourceDataType_Metadata = 3;

// Bakabase.Abstractions.Models.Domain.Constants.ResourceSource
export const ResourceSource_PathMark = 1;
export const ResourceSource_Steam = 2;
export const ResourceSource_DLsite = 3;
export const ResourceSource_ExHentai = 4;
export const ResourceSource_Aigc = 5;
export const ResourceSource_Bangumi = 6;

// Bakabase.Abstractions.Models.Domain.Constants.ResourceStatus
export const ResourceStatus_Active = 1;
export const ResourceStatus_Absent = 2;
export const ResourceStatus_Unavailable = 3;

// Bakabase.Abstractions.Models.Domain.Constants.ResourceTag
export const ResourceTag_IsParent = 1;
export const ResourceTag_Pinned = 2;

// Bakabase.Abstractions.Models.Domain.Constants.RuleQueueAction
export const RuleQueueAction_Apply = 1;
export const RuleQueueAction_Reevaluate = 2;
export const RuleQueueAction_FileSystemChange = 3;

// Bakabase.Abstractions.Models.Domain.Constants.RuleQueueStatus
export const RuleQueueStatus_Pending = 0;
export const RuleQueueStatus_Processing = 1;
export const RuleQueueStatus_Completed = 2;
export const RuleQueueStatus_Failed = 3;

// Bakabase.Abstractions.Models.Domain.Constants.SearchCombinator
export const SearchCombinator_And = 1;
export const SearchCombinator_Or = 2;

// Bakabase.Abstractions.Models.Domain.Constants.SearchOperation
export const SearchOperation_Equals = 1;
export const SearchOperation_NotEquals = 2;
export const SearchOperation_Contains = 3;
export const SearchOperation_NotContains = 4;
export const SearchOperation_StartsWith = 5;
export const SearchOperation_NotStartsWith = 6;
export const SearchOperation_EndsWith = 7;
export const SearchOperation_NotEndsWith = 8;
export const SearchOperation_GreaterThan = 9;
export const SearchOperation_LessThan = 10;
export const SearchOperation_GreaterThanOrEquals = 11;
export const SearchOperation_LessThanOrEquals = 12;
export const SearchOperation_IsNull = 13;
export const SearchOperation_IsNotNull = 14;
export const SearchOperation_In = 15;
export const SearchOperation_NotIn = 16;
export const SearchOperation_Matches = 17;
export const SearchOperation_NotMatches = 18;

// Bakabase.Abstractions.Models.Domain.Constants.SpecialTextType
export const SpecialTextType_Useless = 1;
export const SpecialTextType_Wrapper = 3;
export const SpecialTextType_Standardization = 4;
export const SpecialTextType_Volume = 6;
export const SpecialTextType_Trim = 7;
export const SpecialTextType_DateTime = 8;
export const SpecialTextType_Language = 9;

// Bakabase.Abstractions.Models.Domain.Constants.StandardValueType
export const StandardValueType_String = 1;
export const StandardValueType_ListString = 2;
export const StandardValueType_Decimal = 3;
export const StandardValueType_Link = 4;
export const StandardValueType_Boolean = 5;
export const StandardValueType_DateTime = 6;
export const StandardValueType_Time = 7;
export const StandardValueType_ListListString = 8;
export const StandardValueType_ListTag = 9;

// Bakabase.Abstractions.Models.Domain.ResolverConfigFieldType
export const ResolverConfigFieldType_String = 1;
export const ResolverConfigFieldType_Password = 2;
export const ResolverConfigFieldType_StringList = 3;
export const ResolverConfigFieldType_DirectoryList = 4;

// Bakabase.Abstractions.Models.View.Constants.CategoryResourceDisplayNameSegmentType
export const CategoryResourceDisplayNameSegmentType_StaticText = 1;
export const CategoryResourceDisplayNameSegmentType_Property = 2;
export const CategoryResourceDisplayNameSegmentType_LeftWrapper = 3;
export const CategoryResourceDisplayNameSegmentType_RightWrapper = 4;

// Bakabase.Infrastructures.Components.App.Models.Constants.AppDistributionType
export const AppDistributionType_WindowsApp = 0;
export const AppDistributionType_MacOsApp = 1;
export const AppDistributionType_LinuxApp = 2;
export const AppDistributionType_Android = 3;
export const AppDistributionType_Ios = 4;
export const AppDistributionType_WindowsServer = 5;
export const AppDistributionType_LinuxServer = 6;

// Bakabase.Infrastructures.Components.App.Models.Constants.MigrationTiming
export const MigrationTiming_BeforeDbMigration = 1;
export const MigrationTiming_AfterDbMigration = 2;

// Bakabase.Infrastructures.Components.App.Models.Constants.OsPlatform
export const OsPlatform_Unknown = 0;
export const OsPlatform_Windows = 1;
export const OsPlatform_Osx = 2;
export const OsPlatform_Linux = 3;
export const OsPlatform_FreeBsd = 4;

// Bakabase.Infrastructures.Components.App.Relocation.DataPathValidator+RefusalReason
export const RefusalReason_None = 0;
export const RefusalReason_RelativePath = 1;
export const RefusalReason_SameAsCurrent = 2;
export const RefusalReason_CircularContainment = 3;
export const RefusalReason_InsideInstall = 4;
export const RefusalReason_InsufficientSpace = 5;
export const RefusalReason_SystemPath = 6;
export const RefusalReason_NoWritePermission = 7;

// Bakabase.Infrastructures.Components.App.Relocation.DataPathValidator+TargetState
export const TargetState_Unknown = 0;
export const TargetState_NeedsCopy = 1;
export const TargetState_HasBakabaseData = 2;

// Bakabase.Infrastructures.Components.App.Relocation.RelocationMode
export const RelocationMode_UseTarget = 1;
export const RelocationMode_MergeOverwrite = 2;

// Bakabase.Infrastructures.Components.App.Relocation.RelocationOutcomeKind
export const RelocationOutcomeKind_Success = 0;
export const RelocationOutcomeKind_Cancelled = 1;
export const RelocationOutcomeKind_Error = 2;
export const RelocationOutcomeKind_NoMarker = 3;
export const RelocationOutcomeKind_NoOp = 4;
export const RelocationOutcomeKind_UnknownSchemaVersion = 5;

// Bakabase.Infrastructures.Components.App.Relocation.RelocationPhase
export const RelocationPhase_Starting = 0;
export const RelocationPhase_Copying = 1;
export const RelocationPhase_Validating = 2;
export const RelocationPhase_Replacing = 3;
export const RelocationPhase_Finalizing = 4;
export const RelocationPhase_Done = 5;

// Bakabase.Infrastructures.Components.App.Upgrade.Abstractions.UpdaterStatus
export const UpdaterStatus_Idle = 1;
export const UpdaterStatus_Running = 2;
export const UpdaterStatus_PendingRestart = 3;
export const UpdaterStatus_UpToDate = 4;
export const UpdaterStatus_Failed = 5;

// Bakabase.Infrastructures.Components.Gui.CloseBehavior
export const CloseBehavior_Prompt = 0;
export const CloseBehavior_Exit = 1;
export const CloseBehavior_Minimize = 2;
export const CloseBehavior_Cancel = 1000;

// Bakabase.Infrastructures.Components.Gui.IconType
export const IconType_UnknownFile = 1;
export const IconType_Directory = 2;
export const IconType_Dynamic = 3;

// Bakabase.Infrastructures.Components.Gui.UiTheme
export const UiTheme_FollowSystem = 0;
export const UiTheme_Light = 1;
export const UiTheme_Dark = 2;

// Bakabase.InsideWorld.Business.Components.Compression.CompressedFileService+OverwriteMode
export const OverwriteMode_None = 0;
export const OverwriteMode_OverwriteAll = 1;
export const OverwriteMode_SkipExisting = 2;

// Bakabase.InsideWorld.Business.Components.Compression.CompressedFileService+ProgressOutputTarget
export const ProgressOutputTarget_StandardOutput = 0;
export const ProgressOutputTarget_StandardError = 1;

// Bakabase.InsideWorld.Business.Components.Compression.DLsiteArchiveExtractor+ArchiveFormat
export const ArchiveFormat_Unknown = 0;
export const ArchiveFormat_Zip = 1;
export const ArchiveFormat_Rar = 2;

// Bakabase.InsideWorld.Business.Components.Dependency.Abstractions.Models.Constants.DependentComponentStatus
export const DependentComponentStatus_NotInstalled = 1;
export const DependentComponentStatus_Installed = 2;
export const DependentComponentStatus_Installing = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloaderStatus
export const DownloaderStatus_JustCreated = 0;
export const DownloaderStatus_Starting = 100;
export const DownloaderStatus_Downloading = 200;
export const DownloaderStatus_Complete = 300;
export const DownloaderStatus_Failed = 400;
export const DownloaderStatus_Stopping = 500;
export const DownloaderStatus_Stopped = 600;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloaderStopBy
export const DownloaderStopBy_ManuallyStop = 1;
export const DownloaderStopBy_AppendToTheQueue = 2;
export const DownloaderStopBy_Defer = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloadTaskAction
export const DownloadTaskAction_StartManually = 1;
export const DownloadTaskAction_Restart = 2;
export const DownloadTaskAction_Disable = 3;
export const DownloadTaskAction_StartAutomatically = 4;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloadTaskActionOnConflict
export const DownloadTaskActionOnConflict_NotSet = 0;
export const DownloadTaskActionOnConflict_StopOthers = 1;
export const DownloadTaskActionOnConflict_Ignore = 2;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloadTaskDbModelStatus
export const DownloadTaskDbModelStatus_InProgress = 100;
export const DownloadTaskDbModelStatus_Disabled = 200;
export const DownloadTaskDbModelStatus_Complete = 300;
export const DownloadTaskDbModelStatus_Failed = 400;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloadTaskStartMode
export const DownloadTaskStartMode_AutoStart = 1;
export const DownloadTaskStartMode_ManualStart = 2;

// Bakabase.InsideWorld.Business.Components.Downloader.Abstractions.Models.Constants.DownloadTaskStatus
export const DownloadTaskStatus_Idle = 100;
export const DownloadTaskStatus_InQueue = 200;
export const DownloadTaskStatus_Starting = 300;
export const DownloadTaskStatus_Downloading = 400;
export const DownloadTaskStatus_Stopping = 500;
export const DownloadTaskStatus_Complete = 600;
export const DownloadTaskStatus_Failed = 700;
export const DownloadTaskStatus_Disabled = 800;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Bilibili.BilibiliDownloadTaskType
export const BilibiliDownloadTaskType_Favorites = 1;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Bilibili.BilibiliNamingFields
export const BilibiliNamingFields_UploaderId = 0;
export const BilibiliNamingFields_UploaderName = 1;
export const BilibiliNamingFields_AId = 2;
export const BilibiliNamingFields_BvId = 3;
export const BilibiliNamingFields_PostTitle = 4;
export const BilibiliNamingFields_CId = 5;
export const BilibiliNamingFields_PartNo = 6;
export const BilibiliNamingFields_PartName = 7;
export const BilibiliNamingFields_QualityName = 8;
export const BilibiliNamingFields_Extension = 9;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Cien.CienDownloadTaskType
export const CienDownloadTaskType_Creator = 1;
export const CienDownloadTaskType_Following = 2;
export const CienDownloadTaskType_SinglePost = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Cien.CienNamingFields
export const CienNamingFields_ArticleId = 0;
export const CienNamingFields_ArticleTitle = 1;
export const CienNamingFields_PublishDate = 2;
export const CienNamingFields_AuthorId = 3;
export const CienNamingFields_AuthorName = 4;
export const CienNamingFields_FileNo = 5;
export const CienNamingFields_Extension = 6;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.ExHentai.ExHentaiDownloadTaskType
export const ExHentaiDownloadTaskType_SingleWork = 1;
export const ExHentaiDownloadTaskType_Watched = 2;
export const ExHentaiDownloadTaskType_List = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.ExHentai.ExHentaiNamingFields
export const ExHentaiNamingFields_GalleryId = 0;
export const ExHentaiNamingFields_GalleryToken = 1;
export const ExHentaiNamingFields_RawName = 2;
export const ExHentaiNamingFields_Name = 3;
export const ExHentaiNamingFields_Category = 4;
export const ExHentaiNamingFields_PageTitle = 5;
export const ExHentaiNamingFields_Extension = 6;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Fanbox.FanboxDownloadTaskType
export const FanboxDownloadTaskType_Creator = 1;
export const FanboxDownloadTaskType_Following = 2;
export const FanboxDownloadTaskType_SinglePost = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Fanbox.FanboxNamingFields
export const FanboxNamingFields_PostId = 0;
export const FanboxNamingFields_PostTitle = 1;
export const FanboxNamingFields_PublishDate = 2;
export const FanboxNamingFields_CreatorId = 3;
export const FanboxNamingFields_CreatorName = 4;
export const FanboxNamingFields_FileNo = 5;
export const FanboxNamingFields_Extension = 6;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Fantia.FantiaDownloadTaskType
export const FantiaDownloadTaskType_Creator = 1;
export const FantiaDownloadTaskType_Following = 2;
export const FantiaDownloadTaskType_SinglePost = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Fantia.FantiaNamingFields
export const FantiaNamingFields_PostId = 0;
export const FantiaNamingFields_PostTitle = 1;
export const FantiaNamingFields_PublishDate = 2;
export const FantiaNamingFields_FanclubId = 3;
export const FantiaNamingFields_FanclubName = 4;
export const FantiaNamingFields_FileNo = 5;
export const FantiaNamingFields_Extension = 6;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Patreon.PatreonDownloadTaskType
export const PatreonDownloadTaskType_Creator = 1;
export const PatreonDownloadTaskType_Following = 2;
export const PatreonDownloadTaskType_SinglePost = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Patreon.PatreonNamingFields
export const PatreonNamingFields_PostId = 0;
export const PatreonNamingFields_PostTitle = 1;
export const PatreonNamingFields_PublishDate = 2;
export const PatreonNamingFields_CreatorId = 3;
export const PatreonNamingFields_CreatorName = 4;
export const PatreonNamingFields_TierLevel = 5;
export const PatreonNamingFields_FileNo = 6;
export const PatreonNamingFields_Extension = 7;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Pixiv.PixivDownloadTaskType
export const PixivDownloadTaskType_Search = 1;
export const PixivDownloadTaskType_Ranking = 2;
export const PixivDownloadTaskType_Following = 3;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.Downloaders.Pixiv.PixivNamingFields
export const PixivNamingFields_IllustrationId = 0;
export const PixivNamingFields_IllustrationTitle = 1;
export const PixivNamingFields_UploadDate = 2;
export const PixivNamingFields_Tags = 3;
export const PixivNamingFields_UserId = 4;
export const PixivNamingFields_UserName = 5;
export const PixivNamingFields_PageNo = 6;
export const PixivNamingFields_Extension = 7;

// Bakabase.InsideWorld.Business.Components.Downloader.Components.RangeCheckpointContext+AnalyzeResult
export const AnalyzeResult_AllTaskIsDone = 1;
export const AnalyzeResult_Skip = 2;
export const AnalyzeResult_Download = 3;

// Bakabase.InsideWorld.Business.Components.FileExplorer.IwFsAttribute
export const IwFsAttribute_Hidden = 1;

// Bakabase.InsideWorld.Business.Components.FileExplorer.IwFsEntryChangeType
export const IwFsEntryChangeType_Created = 1;
export const IwFsEntryChangeType_Renamed = 2;
export const IwFsEntryChangeType_Changed = 3;
export const IwFsEntryChangeType_Deleted = 4;

// Bakabase.InsideWorld.Business.Components.FileExplorer.IwFsType
export const IwFsType_Unknown = 0;
export const IwFsType_Directory = 100;
export const IwFsType_Image = 200;
export const IwFsType_CompressedFileEntry = 300;
export const IwFsType_CompressedFilePart = 400;
export const IwFsType_Symlink = 500;
export const IwFsType_Video = 600;
export const IwFsType_Audio = 700;
export const IwFsType_Drive = 1000;
export const IwFsType_Invalid = 10000;

// Bakabase.InsideWorld.Business.Components.FileNameModifier.Models.FileNameModifierCaseType
export const FileNameModifierCaseType_TitleCase = 1;
export const FileNameModifierCaseType_UpperCase = 2;
export const FileNameModifierCaseType_LowerCase = 3;
export const FileNameModifierCaseType_CamelCase = 4;
export const FileNameModifierCaseType_PascalCase = 5;

// Bakabase.InsideWorld.Business.Components.FileNameModifier.Models.FileNameModifierFileNameTarget
export const FileNameModifierFileNameTarget_FileName = 1;
export const FileNameModifierFileNameTarget_FileNameWithoutExtension = 2;
export const FileNameModifierFileNameTarget_Extension = 3;
export const FileNameModifierFileNameTarget_ExtensionWithoutDot = 4;

// Bakabase.InsideWorld.Business.Components.FileNameModifier.Models.FileNameModifierOperationType
export const FileNameModifierOperationType_Insert = 1;
export const FileNameModifierOperationType_AddDateTime = 2;
export const FileNameModifierOperationType_Delete = 3;
export const FileNameModifierOperationType_Replace = 4;
export const FileNameModifierOperationType_ChangeCase = 5;
export const FileNameModifierOperationType_AddAlphabetSequence = 6;
export const FileNameModifierOperationType_Reverse = 7;

// Bakabase.InsideWorld.Business.Components.FileNameModifier.Models.FileNameModifierPosition
export const FileNameModifierPosition_Start = 1;
export const FileNameModifierPosition_End = 2;
export const FileNameModifierPosition_AtPosition = 3;
export const FileNameModifierPosition_AfterText = 4;
export const FileNameModifierPosition_BeforeText = 5;

// Bakabase.InsideWorld.Business.Components.PostParser.Models.Domain.Constants.PostParserSource
export const PostParserSource_SoulPlus = 5;

// Bakabase.InsideWorld.Business.Components.PostParser.Models.Domain.Constants.PostParserTaskStatus
export const PostParserTaskStatus_None = 0;
export const PostParserTaskStatus_Pending = 1;
export const PostParserTaskStatus_Complete = 2;
export const PostParserTaskStatus_Failed = 3;
export const PostParserTaskStatus_Deleted = 4;

// Bakabase.InsideWorld.Business.Components.PostParser.Models.Domain.Constants.PostParseTarget
export const PostParseTarget_DownloadInfo = 1;

// Bakabase.InsideWorld.Business.Components.Search.Index.IndexOperationType
export const IndexOperationType_Update = 0;
export const IndexOperationType_Remove = 1;

// Bakabase.InsideWorld.Business.Models.Domain.Constants.BackgroundTaskName
export const BackgroundTaskName_SyncMediaLibrary = 1;
export const BackgroundTaskName_PrepareCache = 2;
export const BackgroundTaskName_MoveFiles = 3;
export const BackgroundTaskName_Enhance = 4;

// Bakabase.InsideWorld.Business.Models.Domain.Constants.BuiltinPropertyForDisplayName
export const BuiltinPropertyForDisplayName_Filename = 15;
export const BuiltinPropertyForDisplayName_Name = 27;

// Bakabase.InsideWorld.Models.Configs.NetworkOptions+ProxyMode
export const ProxyMode_DoNotUse = 0;
export const ProxyMode_UseSystem = 1;
export const ProxyMode_UseCustom = 2;

// Bakabase.InsideWorld.Models.Constants.AdditionalCoverDiscoveringSource
export const AdditionalCoverDiscoveringSource_CompressedFile = 1;
export const AdditionalCoverDiscoveringSource_Video = 2;

// Bakabase.InsideWorld.Models.Constants.AdditionalItems.CustomPropertyAdditionalItem
export const CustomPropertyAdditionalItem_None = 0;
export const CustomPropertyAdditionalItem_ValueCount = 2;

// Bakabase.InsideWorld.Models.Constants.AdditionalItems.CustomPropertyValueAdditionalItem
export const CustomPropertyValueAdditionalItem_None = 0;
export const CustomPropertyValueAdditionalItem_BizValue = 1;

// Bakabase.InsideWorld.Models.Constants.AdditionalItems.ResourceAdditionalItem
export const ResourceAdditionalItem_None = 0;
export const ResourceAdditionalItem_Properties = 32;
export const ResourceAdditionalItem_Alias = 64;
export const ResourceAdditionalItem_DisplayName = 288;
export const ResourceAdditionalItem_HasChildren = 512;
export const ResourceAdditionalItem_MediaLibraryName = 2048;
export const ResourceAdditionalItem_Cover = 16416;
export const ResourceAdditionalItem_PlayableItem = 32768;
export const ResourceAdditionalItem_All = 52064;

// Bakabase.InsideWorld.Models.Constants.Aos.PasswordSearchOrder
export const PasswordSearchOrder_Latest = 1;
export const PasswordSearchOrder_Frequency = 2;

// Bakabase.InsideWorld.Models.Constants.Aos.ResourceSearchSortableProperty
export const ResourceSearchSortableProperty_FileCreateDt = 1;
export const ResourceSearchSortableProperty_FileModifyDt = 2;
export const ResourceSearchSortableProperty_Filename = 3;
export const ResourceSearchSortableProperty_AddDt = 6;
export const ResourceSearchSortableProperty_PlayedAt = 11;
export const ResourceSearchSortableProperty_HealthScore = 12;

// Bakabase.InsideWorld.Models.Constants.CookieValidatorTarget
export const CookieValidatorTarget_BiliBili = 1;
export const CookieValidatorTarget_ExHentai = 2;
export const CookieValidatorTarget_Pixiv = 3;
export const CookieValidatorTarget_Bangumi = 4;
export const CookieValidatorTarget_SoulPlus = 5;
export const CookieValidatorTarget_DLsite = 6;
export const CookieValidatorTarget_Fanbox = 7;
export const CookieValidatorTarget_Fantia = 8;
export const CookieValidatorTarget_Cien = 9;
export const CookieValidatorTarget_Patreon = 10;

// Bakabase.InsideWorld.Models.Constants.CoverFit
export const CoverFit_Contain = 1;
export const CoverFit_Cover = 2;

// Bakabase.InsideWorld.Models.Constants.CoverSaveMode
export const CoverSaveMode_Replace = 1;
export const CoverSaveMode_Prepend = 2;

// Bakabase.InsideWorld.Models.Constants.CoverSelectOrder
export const CoverSelectOrder_FilenameAscending = 1;
export const CoverSelectOrder_FileModifyDtDescending = 2;

// Bakabase.InsideWorld.Models.Constants.MediaLibrarySyncStep
export const MediaLibrarySyncStep_Filtering = 0;
export const MediaLibrarySyncStep_AcquireFileSystemInfo = 1;
export const MediaLibrarySyncStep_CleanResources = 2;
export const MediaLibrarySyncStep_CompareResources = 3;
export const MediaLibrarySyncStep_SaveResources = 4;

// Bakabase.InsideWorld.Models.Constants.MediaType
export const MediaType_Image = 1;
export const MediaType_Audio = 2;
export const MediaType_Video = 3;
export const MediaType_Text = 4;
export const MediaType_Application = 5;
export const MediaType_Unknown = 1000;

// Bakabase.InsideWorld.Models.Constants.PlaylistItemType
export const PlaylistItemType_Resource = 1;
export const PlaylistItemType_Video = 2;
export const PlaylistItemType_Image = 3;
export const PlaylistItemType_Audio = 4;

// Bakabase.InsideWorld.Models.Constants.ResourceProperty
export const ResourceProperty_RootPath = 1;
export const ResourceProperty_ParentResource = 2;
export const ResourceProperty_Resource = 3;
export const ResourceProperty_Introduction = 12;
export const ResourceProperty_Rating = 13;
export const ResourceProperty_CustomProperty = 14;
export const ResourceProperty_Filename = 15;
export const ResourceProperty_DirectoryPath = 16;
export const ResourceProperty_CreatedAt = 17;
export const ResourceProperty_FileCreatedAt = 18;
export const ResourceProperty_FileModifiedAt = 19;
export const ResourceProperty_Cover = 22;
export const ResourceProperty_PlayedAt = 23;
export const ResourceProperty_MediaLibraryV2 = 24;
export const ResourceProperty_MediaLibraryV2Multi = 25;
export const ResourceProperty_Source = 26;
export const ResourceProperty_Name = 27;
export const ResourceProperty_HealthScore = 28;
export const ResourceProperty_BangumiSubjectId = 29;
export const ResourceProperty_BangumiSubjectType = 30;
export const ResourceProperty_EpisodeCount = 31;
export const ResourceProperty_AirDate = 32;

// Bakabase.InsideWorld.Models.Constants.SearchableReservedProperty
export const SearchableReservedProperty_Introduction = 12;
export const SearchableReservedProperty_Rating = 13;
export const SearchableReservedProperty_FileName = 15;
export const SearchableReservedProperty_DirectoryPath = 16;
export const SearchableReservedProperty_CreatedAt = 17;
export const SearchableReservedProperty_FileCreatedAt = 18;
export const SearchableReservedProperty_FileModifiedAt = 19;
export const SearchableReservedProperty_Cover = 22;
export const SearchableReservedProperty_MediaLibraryV2 = 24;
export const SearchableReservedProperty_MediaLibraryV2Multi = 25;
export const SearchableReservedProperty_Source = 26;
export const SearchableReservedProperty_Name = 27;
export const SearchableReservedProperty_BangumiSubjectId = 29;
export const SearchableReservedProperty_BangumiSubjectType = 30;
export const SearchableReservedProperty_EpisodeCount = 31;
export const SearchableReservedProperty_AirDate = 32;

// Bakabase.InsideWorld.Models.Constants.StartupPage
export const StartupPage_Default = 0;
export const StartupPage_Resource = 1;

// Bakabase.InsideWorld.Models.Constants.ThirdPartyId
export const ThirdPartyId_Bilibili = 1;
export const ThirdPartyId_ExHentai = 2;
export const ThirdPartyId_Pixiv = 3;
export const ThirdPartyId_Bangumi = 4;
export const ThirdPartyId_SoulPlus = 5;
export const ThirdPartyId_DLsite = 6;
export const ThirdPartyId_Fanbox = 7;
export const ThirdPartyId_Fantia = 8;
export const ThirdPartyId_Cien = 9;
export const ThirdPartyId_Patreon = 10;
export const ThirdPartyId_Tmdb = 11;
export const ThirdPartyId_Steam = 12;

// Bakabase.Modules.AI.Models.Domain.AiFeature
export const AiFeature_Default = 0;
export const AiFeature_Enhancer = 1;
export const AiFeature_Translation = 2;
export const AiFeature_FileProcessor = 3;
export const AiFeature_PostParser = 4;
export const AiFeature_Chat = 5;

// Bakabase.Modules.AI.Models.Domain.AigcArtifactResourceMode
export const AigcArtifactResourceMode_PerArtifact = 1;
export const AigcArtifactResourceMode_PerRun = 2;

// Bakabase.Modules.AI.Models.Domain.AigcGenerationStatus
export const AigcGenerationStatus_Pending = 1;
export const AigcGenerationStatus_Running = 2;
export const AigcGenerationStatus_Succeeded = 3;
export const AigcGenerationStatus_Failed = 4;
export const AigcGenerationStatus_Imported = 5;
export const AigcGenerationStatus_Cancelled = 6;

// Bakabase.Modules.AI.Models.Domain.AigcMediaType
export const AigcMediaType_Image = 1;
export const AigcMediaType_Text = 2;
export const AigcMediaType_Audio = 3;
export const AigcMediaType_Video = 4;
export const AigcMediaType_Other = 99;

// Bakabase.Modules.AI.Models.Domain.AiProviderCapability
export const AiProviderCapability_None = 0;
export const AiProviderCapability_Llm = 1;
export const AiProviderCapability_Aigc = 2;

// Bakabase.Modules.AI.Models.Domain.AiProviderKind
export const AiProviderKind_OpenAI = 1;
export const AiProviderKind_Claude = 2;
export const AiProviderKind_Ollama = 3;
export const AiProviderKind_DashScope = 4;
export const AiProviderKind_Gemini = 5;
export const AiProviderKind_StableDiffusionWebUI = 100;
export const AiProviderKind_ComfyUI = 101;
export const AiProviderKind_HttpCustom = 199;

// Bakabase.Modules.AI.Models.Domain.LlmCallStatus
export const LlmCallStatus_Success = 1;
export const LlmCallStatus_Error = 2;
export const LlmCallStatus_Timeout = 3;
export const LlmCallStatus_Cancelled = 4;

// Bakabase.Modules.AI.Models.Domain.LlmCapabilities
export const LlmCapabilities_None = 0;
export const LlmCapabilities_Chat = 1;
export const LlmCapabilities_ToolCalling = 2;
export const LlmCapabilities_Vision = 4;
export const LlmCapabilities_Streaming = 8;
export const LlmCapabilities_Embedding = 16;
export const LlmCapabilities_JsonMode = 32;

// Bakabase.Modules.AI.Models.Input.AigcGeneratorComfyUIImportStatus
export const AigcGeneratorComfyUIImportStatus_Imported = 1;
export const AigcGeneratorComfyUIImportStatus_SkippedDuplicate = 2;
export const AigcGeneratorComfyUIImportStatus_SkippedInvalidJson = 3;
export const AigcGeneratorComfyUIImportStatus_SkippedNotComfyUIWorkflow = 4;
export const AigcGeneratorComfyUIImportStatus_Failed = 5;

// Bakabase.Modules.AI.Services.ChatStreamEventType
export const ChatStreamEventType_TextDelta = 1;
export const ChatStreamEventType_ToolCallStart = 2;
export const ChatStreamEventType_ToolCallResult = 3;
export const ChatStreamEventType_Done = 4;
export const ChatStreamEventType_Error = 5;

// Bakabase.Modules.AI.Services.FileOperationType
export const FileOperationType_Rename = 1;
export const FileOperationType_Move = 2;
export const FileOperationType_CreateDirectory = 3;

// Bakabase.Modules.Alias.Models.Domain.Constants.AliasExceptionType
export const AliasExceptionType_ConflictAliasGroup = 1;

// Bakabase.Modules.BulkModification.Abstractions.Models.Constants.BulkModificationDiffType
export const BulkModificationDiffType_Added = 1;
export const BulkModificationDiffType_Removed = 2;
export const BulkModificationDiffType_Modified = 3;

// Bakabase.Modules.BulkModification.Abstractions.Models.Constants.BulkModificationProcessorValueType
export const BulkModificationProcessorValueType_ManuallyInput = 1;
export const BulkModificationProcessorValueType_Variable = 2;

// Bakabase.Modules.BulkModification.Components.Processors.Boolean.BulkModificationBooleanProcessOperation
export const BulkModificationBooleanProcessOperation_Delete = 1;
export const BulkModificationBooleanProcessOperation_SetWithFixedValue = 2;
export const BulkModificationBooleanProcessOperation_Toggle = 3;

// Bakabase.Modules.BulkModification.Components.Processors.DateTime.BulkModificationDateTimeProcessOperation
export const BulkModificationDateTimeProcessOperation_Delete = 1;
export const BulkModificationDateTimeProcessOperation_SetWithFixedValue = 2;
export const BulkModificationDateTimeProcessOperation_AddDays = 3;
export const BulkModificationDateTimeProcessOperation_SubtractDays = 4;
export const BulkModificationDateTimeProcessOperation_AddMonths = 5;
export const BulkModificationDateTimeProcessOperation_SubtractMonths = 6;
export const BulkModificationDateTimeProcessOperation_AddYears = 7;
export const BulkModificationDateTimeProcessOperation_SubtractYears = 8;
export const BulkModificationDateTimeProcessOperation_SetToNow = 9;

// Bakabase.Modules.BulkModification.Components.Processors.Decimal.BulkModificationDecimalProcessOperation
export const BulkModificationDecimalProcessOperation_Delete = 1;
export const BulkModificationDecimalProcessOperation_SetWithFixedValue = 2;
export const BulkModificationDecimalProcessOperation_Add = 3;
export const BulkModificationDecimalProcessOperation_Subtract = 4;
export const BulkModificationDecimalProcessOperation_Multiply = 5;
export const BulkModificationDecimalProcessOperation_Divide = 6;
export const BulkModificationDecimalProcessOperation_Round = 7;
export const BulkModificationDecimalProcessOperation_Ceil = 8;
export const BulkModificationDecimalProcessOperation_Floor = 9;

// Bakabase.Modules.BulkModification.Components.Processors.Link.BulkModificationLinkProcessOperation
export const BulkModificationLinkProcessOperation_Delete = 1;
export const BulkModificationLinkProcessOperation_SetWithFixedValue = 2;
export const BulkModificationLinkProcessOperation_SetText = 3;
export const BulkModificationLinkProcessOperation_SetUrl = 4;
export const BulkModificationLinkProcessOperation_ModifyText = 5;
export const BulkModificationLinkProcessOperation_ModifyUrl = 6;

// Bakabase.Modules.BulkModification.Components.Processors.ListListString.BulkModificationListListStringProcessOperation
export const BulkModificationListListStringProcessOperation_Delete = 1;
export const BulkModificationListListStringProcessOperation_SetWithFixedValue = 2;
export const BulkModificationListListStringProcessOperation_Append = 3;
export const BulkModificationListListStringProcessOperation_Prepend = 4;
export const BulkModificationListListStringProcessOperation_Remove = 5;

// Bakabase.Modules.BulkModification.Components.Processors.ListString.BulkModificationListStringProcessOperation
export const BulkModificationListStringProcessOperation_SetWithFixedValue = 1;
export const BulkModificationListStringProcessOperation_Append = 2;
export const BulkModificationListStringProcessOperation_Prepend = 3;
export const BulkModificationListStringProcessOperation_Modify = 4;
export const BulkModificationListStringProcessOperation_Delete = 5;

// Bakabase.Modules.BulkModification.Components.Processors.ListTag.BulkModificationListTagProcessOperation
export const BulkModificationListTagProcessOperation_Delete = 1;
export const BulkModificationListTagProcessOperation_SetWithFixedValue = 2;
export const BulkModificationListTagProcessOperation_Append = 3;
export const BulkModificationListTagProcessOperation_Prepend = 4;
export const BulkModificationListTagProcessOperation_Remove = 5;

// Bakabase.Modules.BulkModification.Components.Processors.String.BulkModificationStringProcessOperation
export const BulkModificationStringProcessOperation_Delete = 1;
export const BulkModificationStringProcessOperation_SetWithFixedValue = 2;
export const BulkModificationStringProcessOperation_AddToStart = 3;
export const BulkModificationStringProcessOperation_AddToEnd = 4;
export const BulkModificationStringProcessOperation_AddToAnyPosition = 5;
export const BulkModificationStringProcessOperation_RemoveFromStart = 6;
export const BulkModificationStringProcessOperation_RemoveFromEnd = 7;
export const BulkModificationStringProcessOperation_RemoveFromAnyPosition = 8;
export const BulkModificationStringProcessOperation_ReplaceFromStart = 9;
export const BulkModificationStringProcessOperation_ReplaceFromEnd = 10;
export const BulkModificationStringProcessOperation_ReplaceFromAnyPosition = 11;
export const BulkModificationStringProcessOperation_ReplaceWithRegex = 12;

// Bakabase.Modules.BulkModification.Components.Processors.Time.BulkModificationTimeProcessOperation
export const BulkModificationTimeProcessOperation_Delete = 1;
export const BulkModificationTimeProcessOperation_SetWithFixedValue = 2;
export const BulkModificationTimeProcessOperation_AddHours = 3;
export const BulkModificationTimeProcessOperation_SubtractHours = 4;
export const BulkModificationTimeProcessOperation_AddMinutes = 5;
export const BulkModificationTimeProcessOperation_SubtractMinutes = 6;
export const BulkModificationTimeProcessOperation_AddSeconds = 7;
export const BulkModificationTimeProcessOperation_SubtractSeconds = 8;

// Bakabase.Modules.BulkModification.Models.Domain.Constants.BulkModificationProcessorOptionsItemsFilterBy
export const BulkModificationProcessorOptionsItemsFilterBy_All = 1;
export const BulkModificationProcessorOptionsItemsFilterBy_Containing = 2;
export const BulkModificationProcessorOptionsItemsFilterBy_Matching = 3;

// Bakabase.Modules.Comparison.Models.Domain.Constants.ComparisonMode
export const ComparisonMode_StrictEqual = 0;
export const ComparisonMode_TextSimilarity = 2;
export const ComparisonMode_RegexExtractNumber = 3;
export const ComparisonMode_FixedTolerance = 4;
export const ComparisonMode_RelativeTolerance = 5;
export const ComparisonMode_SetIntersection = 6;
export const ComparisonMode_Subset = 7;
export const ComparisonMode_TimeWindow = 8;
export const ComparisonMode_SameDay = 9;
export const ComparisonMode_ExtensionMap = 10;

// Bakabase.Modules.Comparison.Models.Domain.Constants.NullValueBehavior
export const NullValueBehavior_Skip = 0;
export const NullValueBehavior_Fail = 1;
export const NullValueBehavior_Pass = 2;

// Bakabase.Modules.DataCard.Abstractions.Models.Domain.DataCardMatchMode
export const DataCardMatchMode_Any = 1;
export const DataCardMatchMode_All = 2;

// Bakabase.Modules.Enhancer.Abstractions.Models.Domain.Constants.EnhancementAdditionalItem
export const EnhancementAdditionalItem_None = 0;
export const EnhancementAdditionalItem_GeneratedPropertyValue = 1;

// Bakabase.Modules.Enhancer.Abstractions.Models.Domain.Constants.EnhancerTargetOptionsItem
export const EnhancerTargetOptionsItem_AutoBindProperty = 1;
export const EnhancerTargetOptionsItem_AutoMatchMultilevelString = 2;
export const EnhancerTargetOptionsItem_CoverSelectOrder = 3;

// Bakabase.Modules.Enhancer.Components.Enhancers.AI.AiEnhancerTarget
export const AiEnhancerTarget_Properties = 1;

// Bakabase.Modules.Enhancer.Components.Enhancers.Av.AvEnhancerTarget
export const AvEnhancerTarget_Number = 0;
export const AvEnhancerTarget_Title = 1;
export const AvEnhancerTarget_OriginalTitle = 2;
export const AvEnhancerTarget_Actor = 3;
export const AvEnhancerTarget_Tags = 4;
export const AvEnhancerTarget_Release = 5;
export const AvEnhancerTarget_Year = 6;
export const AvEnhancerTarget_Studio = 7;
export const AvEnhancerTarget_Publisher = 8;
export const AvEnhancerTarget_Series = 9;
export const AvEnhancerTarget_Runtime = 10;
export const AvEnhancerTarget_Director = 11;
export const AvEnhancerTarget_Source = 12;
export const AvEnhancerTarget_Cover = 13;
export const AvEnhancerTarget_Poster = 14;
export const AvEnhancerTarget_Website = 15;
export const AvEnhancerTarget_Mosaic = 16;
export const AvEnhancerTarget_Introduction = 17;

// Bakabase.Modules.Enhancer.Components.Enhancers.Bakabase.BakabaseEnhancerTarget
export const BakabaseEnhancerTarget_Name = 1;
export const BakabaseEnhancerTarget_Publisher = 2;
export const BakabaseEnhancerTarget_ReleaseDt = 3;
export const BakabaseEnhancerTarget_VolumeName = 4;
export const BakabaseEnhancerTarget_VolumeTitle = 5;
export const BakabaseEnhancerTarget_Originals = 6;
export const BakabaseEnhancerTarget_Language = 7;
export const BakabaseEnhancerTarget_Cover = 8;

// Bakabase.Modules.Enhancer.Components.Enhancers.Bangumi.BangumiEnhancerTarget
export const BangumiEnhancerTarget_Name = 1;
export const BangumiEnhancerTarget_Tags = 2;
export const BangumiEnhancerTarget_Introduction = 3;
export const BangumiEnhancerTarget_Rating = 4;
export const BangumiEnhancerTarget_OtherPropertiesInLeftPanel = 5;
export const BangumiEnhancerTarget_Cover = 6;
export const BangumiEnhancerTarget_ChineseName = 7;
export const BangumiEnhancerTarget_BangumiSubjectId = 8;
export const BangumiEnhancerTarget_SubjectType = 9;
export const BangumiEnhancerTarget_TotalEpisodes = 10;
export const BangumiEnhancerTarget_AirDate = 11;
export const BangumiEnhancerTarget_Rank = 12;

// Bakabase.Modules.Enhancer.Components.Enhancers.DLsite.DLsiteEnhancerTarget
export const DLsiteEnhancerTarget_Name = 0;
export const DLsiteEnhancerTarget_Cover = 1;
export const DLsiteEnhancerTarget_PropertiesOnTheRightSideOfCover = 2;
export const DLsiteEnhancerTarget_Introduction = 3;
export const DLsiteEnhancerTarget_Rating = 4;

// Bakabase.Modules.Enhancer.Components.Enhancers.ExHentai.ExHentaiEnhancerTarget
export const ExHentaiEnhancerTarget_Name = 1;
export const ExHentaiEnhancerTarget_Introduction = 2;
export const ExHentaiEnhancerTarget_Rating = 3;
export const ExHentaiEnhancerTarget_Tags = 4;
export const ExHentaiEnhancerTarget_Cover = 5;

// Bakabase.Modules.Enhancer.Components.Enhancers.Kodi.KodiEnhancerTarget
export const KodiEnhancerTarget_Title = 1;
export const KodiEnhancerTarget_OriginalTitle = 2;
export const KodiEnhancerTarget_SortTitle = 3;
export const KodiEnhancerTarget_ShowTitle = 4;
export const KodiEnhancerTarget_Outline = 5;
export const KodiEnhancerTarget_Plot = 6;
export const KodiEnhancerTarget_Tagline = 7;
export const KodiEnhancerTarget_Runtime = 8;
export const KodiEnhancerTarget_Mpaa = 9;
export const KodiEnhancerTarget_PlayCount = 10;
export const KodiEnhancerTarget_LastPlayed = 11;
export const KodiEnhancerTarget_Id = 12;
export const KodiEnhancerTarget_Genres = 13;
export const KodiEnhancerTarget_Countries = 14;
export const KodiEnhancerTarget_Tags = 15;
export const KodiEnhancerTarget_VideoAssetTitle = 16;
export const KodiEnhancerTarget_VideoAssetId = 17;
export const KodiEnhancerTarget_VideoAssetType = 18;
export const KodiEnhancerTarget_HasVideoVersions = 19;
export const KodiEnhancerTarget_HasVideoExtras = 20;
export const KodiEnhancerTarget_IsDefaultVideoVersion = 21;
export const KodiEnhancerTarget_Credits = 22;
export const KodiEnhancerTarget_Director = 23;
export const KodiEnhancerTarget_Premiered = 24;
export const KodiEnhancerTarget_Year = 25;
export const KodiEnhancerTarget_Status = 26;
export const KodiEnhancerTarget_Studio = 27;
export const KodiEnhancerTarget_Trailer = 28;
export const KodiEnhancerTarget_Season = 29;
export const KodiEnhancerTarget_Episode = 30;
export const KodiEnhancerTarget_DisplaySeason = 31;
export const KodiEnhancerTarget_DisplayEpisode = 32;
export const KodiEnhancerTarget_Genre = 33;
export const KodiEnhancerTarget_Code = 34;
export const KodiEnhancerTarget_Aired = 35;
export const KodiEnhancerTarget_DateAdded = 36;
export const KodiEnhancerTarget_Top250 = 37;
export const KodiEnhancerTarget_UserRating = 38;
export const KodiEnhancerTarget_Thumbs = 39;
export const KodiEnhancerTarget_FanartThumbs = 40;
export const KodiEnhancerTarget_UniqueIds = 41;
export const KodiEnhancerTarget_Actors = 42;
export const KodiEnhancerTarget_NamedSeasons = 43;
export const KodiEnhancerTarget_Ratings = 44;
export const KodiEnhancerTarget_Set = 45;
export const KodiEnhancerTarget_Resume = 46;
export const KodiEnhancerTarget_Artist = 47;
export const KodiEnhancerTarget_Album = 48;
export const KodiEnhancerTarget_MusicVideo = 49;
export const KodiEnhancerTarget_Episodes = 50;
export const KodiEnhancerTarget_Directors = 51;
export const KodiEnhancerTarget_Track = 52;
export const KodiEnhancerTarget_Style = 53;
export const KodiEnhancerTarget_Mood = 54;
export const KodiEnhancerTarget_Themes = 55;
export const KodiEnhancerTarget_Compilation = 56;
export const KodiEnhancerTarget_BoxSet = 57;
export const KodiEnhancerTarget_Review = 58;
export const KodiEnhancerTarget_Type = 59;
export const KodiEnhancerTarget_ReleaseStatus = 60;
export const KodiEnhancerTarget_ReleaseDate = 61;
export const KodiEnhancerTarget_OriginalReleaseDate = 62;
export const KodiEnhancerTarget_Label = 63;
export const KodiEnhancerTarget_Duration = 64;
export const KodiEnhancerTarget_Path = 65;
export const KodiEnhancerTarget_Votes = 66;
export const KodiEnhancerTarget_ReleaseType = 67;
export const KodiEnhancerTarget_Rating = 68;
export const KodiEnhancerTarget_SortName = 69;
export const KodiEnhancerTarget_Gender = 70;
export const KodiEnhancerTarget_Disambiguation = 71;
export const KodiEnhancerTarget_Styles = 72;
export const KodiEnhancerTarget_Moods = 73;
export const KodiEnhancerTarget_YearsActive = 74;
export const KodiEnhancerTarget_Born = 75;
export const KodiEnhancerTarget_Formed = 76;
export const KodiEnhancerTarget_Biography = 77;
export const KodiEnhancerTarget_Died = 78;
export const KodiEnhancerTarget_Disbanded = 79;
export const KodiEnhancerTarget_AlbumArtistCredits = 80;

// Bakabase.Modules.Enhancer.Components.Enhancers.Regex.RegexEnhancerTarget
export const RegexEnhancerTarget_CaptureGroups = 0;

// Bakabase.Modules.Enhancer.Components.Enhancers.Tmdb.TmdbEnhancerTarget
export const TmdbEnhancerTarget_Title = 1;
export const TmdbEnhancerTarget_OriginalTitle = 2;
export const TmdbEnhancerTarget_Overview = 3;
export const TmdbEnhancerTarget_Rating = 4;
export const TmdbEnhancerTarget_VoteCount = 5;
export const TmdbEnhancerTarget_ReleaseDate = 6;
export const TmdbEnhancerTarget_Runtime = 7;
export const TmdbEnhancerTarget_Genres = 8;
export const TmdbEnhancerTarget_ProductionCountries = 9;
export const TmdbEnhancerTarget_SpokenLanguages = 10;
export const TmdbEnhancerTarget_Status = 11;
export const TmdbEnhancerTarget_Tagline = 12;
export const TmdbEnhancerTarget_Budget = 13;
export const TmdbEnhancerTarget_Revenue = 14;
export const TmdbEnhancerTarget_Cover = 15;
export const TmdbEnhancerTarget_Backdrop = 16;

// Bakabase.Modules.Enhancer.Models.Domain.Constants.EnhancerId
export const EnhancerId_Bakabase = 1;
export const EnhancerId_ExHentai = 2;
export const EnhancerId_Bangumi = 3;
export const EnhancerId_DLsite = 4;
export const EnhancerId_Regex = 5;
export const EnhancerId_Kodi = 6;
export const EnhancerId_Tmdb = 7;
export const EnhancerId_Av = 8;
export const EnhancerId_AI = 9;

// Bakabase.Modules.Enhancer.Models.Domain.Constants.EnhancerTag
export const EnhancerTag_UseRegex = 1;
export const EnhancerTag_UseKeyword = 2;

// Bakabase.Modules.HealthScore.Components.Predicates.ComparisonOperator
export const ComparisonOperator_Equals = 1;
export const ComparisonOperator_NotEquals = 2;
export const ComparisonOperator_GreaterThan = 3;
export const ComparisonOperator_LessThan = 4;
export const ComparisonOperator_GreaterThanOrEquals = 5;
export const ComparisonOperator_LessThanOrEquals = 6;

// Bakabase.Modules.HealthScore.Components.Predicates.PredicateMediaType
export const PredicateMediaType_All = 0;
export const PredicateMediaType_Video = 1;
export const PredicateMediaType_Image = 2;
export const PredicateMediaType_Audio = 3;
export const PredicateMediaType_Text = 4;
export const PredicateMediaType_Application = 5;

// Bakabase.Modules.HealthScore.Models.ResourceMatcherLeafKind
export const ResourceMatcherLeafKind_Property = 1;
export const ResourceMatcherLeafKind_File = 2;

// Bakabase.Modules.Player.Abstractions.Models.Domain.BatchPlaySkipReason
export const BatchPlaySkipReason_NoPlayableFiles = 1;
export const BatchPlaySkipReason_AllFilesMissing = 2;
export const BatchPlaySkipReason_ResourceNotFound = 3;
export const BatchPlaySkipReason_NoFilesMatchingPlayer = 4;

// Bakabase.Modules.Player.Abstractions.Models.Domain.Constants.BatchPlayCandidateType
export const BatchPlayCandidateType_ProfilePlayer = 1;
export const BatchPlayCandidateType_KnownPlayer = 2;

// Bakabase.Modules.Player.Abstractions.Models.Domain.Constants.BatchPlayCapability
export const BatchPlayCapability_None = 0;
export const BatchPlayCapability_PlaylistFile = 1;
export const BatchPlayCapability_MultiFileArguments = 2;

// Bakabase.Modules.Player.Abstractions.Models.Domain.Constants.BatchPlayFileSelectionMode
export const BatchPlayFileSelectionMode_FirstFilePerResource = 1;
export const BatchPlayFileSelectionMode_AllFiles = 2;

// Bakabase.Modules.Player.Abstractions.Models.Domain.Constants.BatchPlayLaunchMethod
export const BatchPlayLaunchMethod_PlaylistFile = 1;
export const BatchPlayLaunchMethod_MultiFileArguments = 2;

// Bakabase.Modules.Presets.Abstractions.Models.Constants.PresetProperty
export const PresetProperty_Name = 1;
export const PresetProperty_ReleaseDate = 2;
export const PresetProperty_Author = 3;
export const PresetProperty_Publisher = 4;
export const PresetProperty_Series = 5;
export const PresetProperty_Tag = 6;
export const PresetProperty_Language = 7;
export const PresetProperty_Original = 8;
export const PresetProperty_Actor = 9;
export const PresetProperty_VoiceActor = 10;
export const PresetProperty_Duration = 11;
export const PresetProperty_Director = 12;
export const PresetProperty_Singer = 13;
export const PresetProperty_EpisodeCount = 14;
export const PresetProperty_Resolution = 15;
export const PresetProperty_AspectRatio = 16;
export const PresetProperty_SubtitleLanguage = 17;
export const PresetProperty_VideoCodec = 18;
export const PresetProperty_IsCensored = 19;
export const PresetProperty_Is3D = 20;
export const PresetProperty_ImageCount = 21;
export const PresetProperty_IsAi = 22;
export const PresetProperty_Developer = 23;
export const PresetProperty_Character = 24;
export const PresetProperty_AudioFormat = 25;
export const PresetProperty_Bitrate = 26;
export const PresetProperty_Platform = 27;
export const PresetProperty_SubscriptionPlatform = 28;
export const PresetProperty_Type = 29;

// Bakabase.Modules.Presets.Abstractions.Models.Constants.PresetResourceType
export const PresetResourceType_Video = 1000;
export const PresetResourceType_Movie = 1001;
export const PresetResourceType_Anime = 1002;
export const PresetResourceType_Ova = 1003;
export const PresetResourceType_TvSeries = 1004;
export const PresetResourceType_TvShow = 1005;
export const PresetResourceType_Documentary = 1006;
export const PresetResourceType_Clip = 1007;
export const PresetResourceType_LiveStream = 1008;
export const PresetResourceType_VideoSubscription = 1009;
export const PresetResourceType_Av = 1010;
export const PresetResourceType_AvClip = 1011;
export const PresetResourceType_AvSubscription = 1012;
export const PresetResourceType_Mmd = 1013;
export const PresetResourceType_AdultMmd = 1014;
export const PresetResourceType_Vr = 1015;
export const PresetResourceType_VrAv = 1016;
export const PresetResourceType_VrAnime = 1017;
export const PresetResourceType_AiVideo = 1018;
export const PresetResourceType_AsmrVideo = 1019;
export const PresetResourceType_Image = 2000;
export const PresetResourceType_Manga = 2001;
export const PresetResourceType_Comic = 2002;
export const PresetResourceType_Doushijin = 2003;
export const PresetResourceType_Artbook = 2004;
export const PresetResourceType_Illustration = 2005;
export const PresetResourceType_ArtistCg = 2006;
export const PresetResourceType_GameCg = 2007;
export const PresetResourceType_ImageSubscription = 2008;
export const PresetResourceType_IllustrationSubscription = 2009;
export const PresetResourceType_MangaSubscription = 2010;
export const PresetResourceType_Manga3D = 2011;
export const PresetResourceType_Photograph = 2012;
export const PresetResourceType_Cosplay = 2013;
export const PresetResourceType_AiImage = 2014;
export const PresetResourceType_Audio = 3000;
export const PresetResourceType_AsmrAudio = 3001;
export const PresetResourceType_Music = 3002;
export const PresetResourceType_Podcast = 3003;
export const PresetResourceType_Application = 4000;
export const PresetResourceType_Game = 4001;
export const PresetResourceType_Galgame = 4002;
export const PresetResourceType_VrGame = 4003;
export const PresetResourceType_Text = 5000;
export const PresetResourceType_Novel = 5001;
export const PresetResourceType_MotionManga = 10000;
export const PresetResourceType_Mod = 10001;
export const PresetResourceType_Tool = 10002;

// Bakabase.Modules.Property.Components.Properties.Attachment.AttachmentLayout
export const AttachmentLayout_Tile = 0;
export const AttachmentLayout_Carousel = 1;

// Bakabase.Modules.StandardValue.Abstractions.Models.Domain.Constants.StandardValueConversionRule
export const StandardValueConversionRule_Directly = 1;
export const StandardValueConversionRule_Incompatible = 2;
export const StandardValueConversionRule_ValuesWillBeMerged = 4;
export const StandardValueConversionRule_DateWillBeLost = 8;
export const StandardValueConversionRule_StringToTag = 16;
export const StandardValueConversionRule_OnlyFirstValidRemains = 64;
export const StandardValueConversionRule_StringToDateTime = 128;
export const StandardValueConversionRule_StringToTime = 256;
export const StandardValueConversionRule_UrlWillBeLost = 1024;
export const StandardValueConversionRule_StringToNumber = 2048;
export const StandardValueConversionRule_Trim = 8192;
export const StandardValueConversionRule_StringToLink = 16384;
export const StandardValueConversionRule_ValueWillBeSplit = 32768;
export const StandardValueConversionRule_BooleanToNumber = 65536;
export const StandardValueConversionRule_TimeToDateTime = 131072;
export const StandardValueConversionRule_TagGroupWillBeLost = 262144;
export const StandardValueConversionRule_ValueToBoolean = 524288;

// Bakabase.Modules.ThirdParty.Abstractions.Logging.ThirdPartyRequestResultType
export const ThirdPartyRequestResultType_Succeed = 1;
export const ThirdPartyRequestResultType_TimedOut = 2;
export const ThirdPartyRequestResultType_Banned = 3;
export const ThirdPartyRequestResultType_Canceled = 4;
export const ThirdPartyRequestResultType_Failed = 1000;

// Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.BangumiMetadataField
export const BangumiMetadataField_CollectionType = 0;
export const BangumiMetadataField_Rate = 1;
export const BangumiMetadataField_EpStatus = 2;
export const BangumiMetadataField_VolStatus = 3;
export const BangumiMetadataField_Tags = 4;
export const BangumiMetadataField_SubjectType = 5;
export const BangumiMetadataField_SubjectId = 6;
export const BangumiMetadataField_Eps = 7;
export const BangumiMetadataField_AirDate = 8;
export const BangumiMetadataField_Rank = 9;
export const BangumiMetadataField_Summary = 10;

// Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api.EpisodeCollectionType
export const EpisodeCollectionType_None = 0;
export const EpisodeCollectionType_Wish = 1;
export const EpisodeCollectionType_Watched = 2;
export const EpisodeCollectionType_Dropped = 3;

// Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.BangumiSubjectType
export const BangumiSubjectType_All = 0;
export const BangumiSubjectType_Anime = 1;
export const BangumiSubjectType_Book = 2;
export const BangumiSubjectType_Music = 3;
export const BangumiSubjectType_Game = 4;
export const BangumiSubjectType_Real = 5;

// Bakabase.Modules.ThirdParty.ThirdParties.DLsite.DLsiteMetadataField
export const DLsiteMetadataField_Name = 1;
export const DLsiteMetadataField_Introduction = 2;
export const DLsiteMetadataField_Rating = 3;
export const DLsiteMetadataField_CoverUrls = 4;

// Bakabase.Modules.ThirdParty.ThirdParties.ExHentai.ExHentaiMetadataField
export const ExHentaiMetadataField_Name = 1;
export const ExHentaiMetadataField_RawName = 2;
export const ExHentaiMetadataField_Introduction = 3;
export const ExHentaiMetadataField_Rate = 4;
export const ExHentaiMetadataField_Category = 5;
export const ExHentaiMetadataField_CoverUrl = 6;
export const ExHentaiMetadataField_FileCount = 7;
export const ExHentaiMetadataField_PageCount = 8;

// Bakabase.Modules.ThirdParty.ThirdParties.ExHentai.Models.Constants.ExHentaiCategory
export const ExHentaiCategory_Unknown = 0;
export const ExHentaiCategory_Misc = 1;
export const ExHentaiCategory_Doushijin = 2;
export const ExHentaiCategory_Manga = 4;
export const ExHentaiCategory_ArtistCG = 8;
export const ExHentaiCategory_GameCG = 16;
export const ExHentaiCategory_ImageSet = 32;
export const ExHentaiCategory_Cosplay = 64;
export const ExHentaiCategory_AsianPorn = 128;
export const ExHentaiCategory_NonH = 256;
export const ExHentaiCategory_Western = 512;

// Bakabase.Modules.ThirdParty.ThirdParties.ExHentai.Models.Constants.ExHentaiConnectionStatus
export const ExHentaiConnectionStatus_Ok = 1;
export const ExHentaiConnectionStatus_InvalidCookie = 2;
export const ExHentaiConnectionStatus_IpBanned = 3;
export const ExHentaiConnectionStatus_UnknownError = 4;

// Bakabase.Modules.ThirdParty.ThirdParties.Steam.SteamMetadataField
export const SteamMetadataField_Name = 1;
export const SteamMetadataField_Type = 2;
export const SteamMetadataField_ShortDescription = 3;
export const SteamMetadataField_DetailedDescription = 4;
export const SteamMetadataField_HeaderImage = 5;
export const SteamMetadataField_CapsuleImage = 6;
export const SteamMetadataField_Developers = 7;
export const SteamMetadataField_Publishers = 8;
export const SteamMetadataField_Genres = 9;
export const SteamMetadataField_Categories = 10;
export const SteamMetadataField_MetacriticScore = 11;
export const SteamMetadataField_ReleaseDate = 12;

// Bakabase.Modules.Workflow.Abstractions.Models.Domain.Constants.WorkflowActivityCategory
export const WorkflowActivityCategory_Filter = 1;
export const WorkflowActivityCategory_Action = 2;
export const WorkflowActivityCategory_Transform = 3;

// Bakabase.Modules.Workflow.Abstractions.Models.Domain.Constants.WorkflowActivityErrorBehavior
export const WorkflowActivityErrorBehavior_Fail = 1;
export const WorkflowActivityErrorBehavior_Skip = 2;

// Bakabase.Modules.Workflow.Abstractions.Models.Domain.Constants.WorkflowItemTypeBehavior
export const WorkflowItemTypeBehavior_Passthrough = 1;
export const WorkflowItemTypeBehavior_Fixed = 2;
export const WorkflowItemTypeBehavior_AdaptToNext = 3;

// Bakabase.Modules.Workflow.Abstractions.Models.Domain.Constants.WorkflowRunStatus
export const WorkflowRunStatus_Pending = 1;
export const WorkflowRunStatus_Running = 2;
export const WorkflowRunStatus_Success = 3;
export const WorkflowRunStatus_Failed = 4;
export const WorkflowRunStatus_Cancelled = 5;
export const WorkflowRunStatus_Interrupted = 6;

// Bakabase.Service.Models.View.Constants.CompressedFileDetectionResultStatus
export const CompressedFileDetectionResultStatus_Init = 1;
export const CompressedFileDetectionResultStatus_Inprogress = 2;
export const CompressedFileDetectionResultStatus_Complete = 3;
export const CompressedFileDetectionResultStatus_Error = 4;

// Bakabase.Service.Models.View.Constants.DecompressionStatus
export const DecompressionStatus_Pending = 1;
export const DecompressionStatus_Decompressing = 2;
export const DecompressionStatus_Success = 3;
export const DecompressionStatus_Error = 4;

// Bootstrap.Components.Mobiles.Android.Models.Constants.AdbDeviceState
export const AdbDeviceState_Device = 1;
export const AdbDeviceState_Offline = 2;
export const AdbDeviceState_NoDevice = 3;

// Bootstrap.Components.Mobiles.Android.Models.Constants.AdbExceptionCode
export const AdbExceptionCode_Error = 1;
export const AdbExceptionCode_InvalidExitCode = 2;

// Bootstrap.Components.Mobiles.Android.Models.Constants.AdbInternalError
export const AdbInternalError_Error = 1;
export const AdbInternalError_INSTALL_FAILED_ALREADY_EXISTS = 100;
export const AdbInternalError_DELETE_FAILED_INTERNAL_ERROR = 101;
export const AdbInternalError_FailedToConnectDevice = 200;

// Bootstrap.Components.Notification.Abstractions.Models.Constants.MessageStatus
export const MessageStatus_ToBeSent = 0;
export const MessageStatus_Succeed = 1;
export const MessageStatus_Failed = 2;

// Bootstrap.Components.Notification.Abstractions.Models.Constants.NotificationType
export const NotificationType_Os = 1;
export const NotificationType_Email = 2;
export const NotificationType_OsAndEmail = 3;
export const NotificationType_WeChat = 4;
export const NotificationType_Sms = 8;

// Bootstrap.Components.Storage.FileStorageUploadResponseCode
export const FileStorageUploadResponseCode_Success = 0;
export const FileStorageUploadResponseCode_Error = 500;

// Bootstrap.Components.Tasks.Progressor.Abstractions.Models.Constants.ProgressorClientAction
export const ProgressorClientAction_Start = 1;
export const ProgressorClientAction_Stop = 2;
export const ProgressorClientAction_Initialize = 3;

// Bootstrap.Components.Tasks.Progressor.Abstractions.Models.Constants.ProgressorEvent
export const ProgressorEvent_StateChanged = 1;
export const ProgressorEvent_ProgressChanged = 2;
export const ProgressorEvent_ErrorOccurred = 3;

// Bootstrap.Components.Tasks.Progressor.Abstractions.Models.Constants.ProgressorStatus
export const ProgressorStatus_Idle = 1;
export const ProgressorStatus_Running = 2;
export const ProgressorStatus_Complete = 3;
export const ProgressorStatus_Suspended = 4;

// Bootstrap.Components.Texts.Google.Operation
export const Operation_DELETE = 0;
export const Operation_INSERT = 1;
export const Operation_EQUAL = 2;

// Bootstrap.Extensions.MultilevelResourceExtensions+DbType
export const DbType_SqlServer = 1;
export const DbType_Mysql = 2;

// Bootstrap.Models.Constants.CaptchaType
export const CaptchaType_Image = 1;
export const CaptchaType_SmsMessage = 2;

// Bootstrap.Models.Constants.DingSysLevel
export const DingSysLevel_Other = 0;
export const DingSysLevel_MainAdministrator = 1;
export const DingSysLevel_SubAdministrator = 2;
export const DingSysLevel_Boss = 100;

// Bootstrap.Models.Constants.ResponseCode
export const ResponseCode_Success = 0;
export const ResponseCode_NotModified = 304;
export const ResponseCode_InvalidPayloadOrOperation = 400;
export const ResponseCode_Unauthenticated = 401;
export const ResponseCode_Unauthorized = 403;
export const ResponseCode_NotFound = 404;
export const ResponseCode_Conflict = 409;
export const ResponseCode_SystemError = 500;
export const ResponseCode_Timeout = 504;
export const ResponseCode_InvalidCaptcha = 100400;

// Bootstrap.Models.Constants.RuntimeMode
export const RuntimeMode_Dev = 0;
export const RuntimeMode_WinForms = 1;
export const RuntimeMode_Docker = 2;
export const RuntimeMode_MacOS = 3;

// Microsoft.Extensions.Logging.LogLevel
export const LogLevel_Trace = 0;
export const LogLevel_Debug = 1;
export const LogLevel_Information = 2;
export const LogLevel_Warning = 3;
export const LogLevel_Error = 4;
export const LogLevel_Critical = 5;
export const LogLevel_None = 6;



export const ExtensionMediaTypes: Record<string, MediaType> = {
  ".avi": MediaType.Video,
  ".bmp": MediaType.Image,
  ".exe": MediaType.Application,
  ".flac": MediaType.Audio,
  ".flv": MediaType.Video,
  ".gif": MediaType.Image,
  ".ico": MediaType.Image,
  ".jpeg": MediaType.Image,
  ".jpg": MediaType.Image,
  ".m4a": MediaType.Audio,
  ".mid": MediaType.Audio,
  ".midi": MediaType.Audio,
  ".mkv": MediaType.Video,
  ".mp3": MediaType.Audio,
  ".mp4": MediaType.Video,
  ".mpeg": MediaType.Video,
  ".ogg": MediaType.Audio,
  ".png": MediaType.Image,
  ".rmvb": MediaType.Video,
  ".svg": MediaType.Image,
  ".tiff": MediaType.Image,
  ".ts": MediaType.Video,
  ".txt": MediaType.Text,
  ".wav": MediaType.Audio,
  ".weba": MediaType.Audio,
  ".webm": MediaType.Video,
  ".webp": MediaType.Image,
  ".wmv": MediaType.Video,
  "3gp": MediaType.Video,
  "mov": MediaType.Video
};

export const AvSourceIds: readonly string[] = [
  "airav",
  "avsex",
  "avsox",
  "cnmdb",
  "dahlia",
  "dmm",
  "fc2",
  "fc2hub",
  "faleno",
  "fantastica",
  "freejavbt",
  "getchudl",
  "iqqtv",
  "jav321",
  "javbus",
  "javday",
  "javdb",
  "javlibrary",
  "lulubar",
  "mmtv"
] as const;
