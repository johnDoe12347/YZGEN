using MS_WEB.Services.Interfaces;
using MS_WEB.Services.QueryServices;
using MS_WEB.Services.CommandServices;
using MS_WEB.Services.Queries;
using MS_WEB.Services.Commands;
using MS_WEB.Services.Transactions;
using Radzen;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Shared.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IPortSchedulesQueryService, PortSchedulesQueryService>();
            services.AddTransient<IPortSchedulesCommandService, PortSchedulesCommandService>();
            services.AddTransient<IMsmContainerCommandService, MsmContainerCommandService>();
            services.AddTransient<IMsmContainerQueryService, MsmContainerQueryService>();
            services.AddTransient<IMsmCustomsOfficeQueryService, MsmCustomsOfficeQueryService>();
            services.AddTransient<IMsmHsItemQueryService, MsmHsItemQueryService>();
            services.AddTransient<IMsmImdgUnQueryService, MsmImdgUnQueryService>();
            services.AddTransient<IMsmVesselQueryService, MsmVesselQueryService>();
            services.AddTransient<IMstContainerQueryService, MstContainerQueryService>();
            services.AddTransient<IMstPermissionQueryService, MstPermissionQueryService>();
            services.AddTransient<IMstDamageQueryService, MstDamageQueryService>();
            services.AddTransient<IMsmRouteQueryService, MsmRouteQueryService>();
            services.AddTransient<IMsmDemurrageFreeTimeQueryService, MsmDemurrageFreeTimeQueryService>();
            services.AddTransient<IMsmDemurragePriceQueryService, MsmDemurragePriceQueryService>();
            services.AddTransient<IMsmDemurrageFreeTimeCommandService, MsmDemurrageFreeTimeCommandService>();
            services.AddTransient<IMsmDemurragePriceCommandService, MsmDemurragePriceCommandService>();
            services.AddTransient<IMsmRouteCommandService, MsmRouteCommandService>();
            services.AddTransient<IMsmShippingLineQueryService, MsmShippingLineQueryService>();
            services.AddTransient<IMsmStorageUsageFreeTimeQueryService, MsmStorageUsageFreeTimeQueryService>();
            services.AddTransient<IMsmPortQueryService, MsmPortQueryService>();
            services.AddTransient<IMsmPortCommandService, MsmPortCommandService>();
            services.AddTransient<IMsmOperatorQueryService, MsmOperatorQueryService>();
            services.AddTransient<IMsmTerminalCommandService, MsmTerminalCommandService>();
            services.AddTransient<IMsmDemurrageFreeTimeQueryService, MsmDemurrageFreeTimeQueryService>();//追加
            services.AddTransient<IDemurrageFreeTimeUpdateTransactionService, DemurrageFreeTimeUpdateTransactionService>();//追加
            services.AddTransient<IYotYardQueryService, YotYardQueryService>();
            services.AddTransient<IYotWorkResultCommandService, YotWorkResultCommandService>();
            services.AddTransient<IMsmCommonQueryService, MsmCommonQueryService>();
            services.AddTransient<IMstBookingQueryService, MstBookingQueryService>();
            services.AddTransient<IMstPortscheduleCommandService, MstPortscheduleCommandService>();
            services.AddTransient<IUsersQueryService, UsersQueryService>();
            services.AddTransient<IUsersCommandService, UsersCommandService>();
            services.AddTransient<IMstBlQueryService, MstBlQueryService>();
            services.AddTransient<IMstBlCommandService, MstBlCommandService>();
            services.AddTransient<IMstContainerCommandService, MstContainerCommandService>();
            services.AddTransient<IBlSaveTransaction, BlSaveTransactionService>();
            services.AddTransient<IBlImportPermissionSaveTransactionService, BlImportPermissionSaveTransactionService>();
            services.AddTransient<IContainerImportPermissionSaveTransactionService, ContainerImportPermissionSaveTransactionService>();
            services.AddTransient<IMsmCommonChangeQueryService, MsmCommonChangeQueryService>();
            services.AddTransient<IYotWorkResultQueryService, YotWorkResultQueryService>();
            services.AddTransient<IMstReeferMonitoringResultQueryService, MstReeferMonitoringResultQueryService>();
            services.AddTransient<ICtstWorkResultQueryService, CtstWorkResultQueryService>();
            //services.AddTransient<IYotWorkResultCommandService, YotWorkResultCommandService>(); //重複してる？
            services.AddTransient<IYotWorkScheduleQueryService, YotWorkScheduleQueryService>();
            services.AddTransient<IYotWorkScheduleCommandService, YotWorkScheduleCommandService>();
            services.AddTransient<IWorkManagementTransactionService, WorkManagementTransactionService>();
            services.AddTransient<IMstPermissionCommandService, MstPermissionCommandService>();
            services.AddTransient<IGateOutWorkCreateTransactionService, GateOutWorkCreateTransactionService>();
            services.AddTransient<IGateOutWorkConfirmTransactionService, GateOutWorkConfirmTransactionService>();
            services.AddTransient<IYotEirQueryService, YotEirQueryService>();
            services.AddTransient<IGateInWorkCreateTransactionService, GateInWorkCreateTransactionService>();
            services.AddTransient<IMstBookingCommandService, MstBookingCommandService>();
            services.AddTransient<IBookingDeleteTransaction, BookingDeleteTransaction>();
            services.AddTransient<IMstPermissionsQueryService, MstPermissionsQueryService>();
            services.AddTransient<IMstInspectionsQueryService, MstInspectionsQueryService>();
            services.AddTransient<IYotWorkResultsQueryService, YotWorkResultsQueryService>();
            //services.AddTransient<IMsmShippingLineQueryService, MsmShippingLineQueryService>(); //重複してる？
            services.AddTransient<IMsmShippingLinesQueryService, MsmShippingLinesQueryService>();
            services.AddTransient<IShippingLinesDeleteTransactionService, ShippingLinesDeleteTransactionService>();
            //services.AddTransient<IShippingLineSaveTransactionService, ShippingLineSaveTransactionService>(); //使わない→ファイル削除してもいいのか？
            services.AddTransient<IMsmShippingLineCommandService, MsmShippingLineCommandService>();
            services.AddTransient<IMsmDetensionSettingQueryService, MsmDetensionSettingQueryService>();
            services.AddTransient<IMsmTerminalsQueryService, MsmTerminalsQueryService>();
            services.AddTransient<IMstForwardingQueryService, MstForwardingQueryService>();
            services.AddTransient<IMstInspectionQueryService, MstInspectionQueryService>();
            services.AddTransient<IMsmDamageQueryService, MsmDamageQueryService>();
            services.AddTransient<IMstDamageCommandService, MstDamageCommandService>();
            services.AddTransient<IMstNaccsQueryService, MstNaccsQueryService>();
            services.AddTransient<IMstNaccsCommandService, MstNaccsCommandService>();
            services.AddTransient<IBlSplitTransactionService, BlSplitTransactionService>();
            services.AddTransient<IBlSplitSaveTransactionService, BlSplitSaveTransactionService>();
            services.AddTransient<IBlCombineTransactionService, BlCombineTransactionService>();
            services.AddTransient<ICarryOutScheduleRegisterTransactionService, CarryOutScheduleRegisterTransactionService>();
            services.AddTransient<IVesselChangeTransactionService, VesselChangeTransactionService>();
            services.AddTransient<IBookingChangeTransactionService, BookingChangeTransactionService>();
            services.AddTransient<IBookingContainerChangeTransactionService, BookingContainerChangeTransactionService>();
            services.AddTransient<IMstForwardingDeleteTransactionService, MstForwardingDeleteTransactionService>();
            services.AddTransient<IMstForwardingSaveTransactionService, MstForwardingSaveTransactionService>();
            services.AddTransient<IMstInspectionCommandService, MstInspectionCommandService>();
            services.AddTransient<IInspectionSaveTransactionService, InspectionSaveTransactionService>();
            services.AddTransient<IMsmVesselCommandService, MsmVesselCommandService>();
            services.AddTransient<IMsmCommonChangeCommandService, MsmCommonChangeCommandService>();
            services.AddTransient<IMsmDamageCombinationQueryService, MsmDamageCombinationQueryService>();
            services.AddTransient<IMsmDamageCommandService, MsmDamageCommandService>();
            services.AddTransient<IMsmDamageCombinationCommandService, MsmDamageCombinationCommandService>();
            services.AddTransient<IMsmImdgUnCommandService, MsmImdgUnCommandService>();
            services.AddTransient<IMsmHsItemCommandService, MsmHsItemCommandService>();
            services.AddTransient<IMsmMenuAuthorityQueryService, MsmMenuAuthorityQueryService>();
            services.AddTransient<IMsmMenuAuthorityCommandService, MsmMenuAuthorityCommandService>();
            services.AddTransient<IMsmOperatorCommandService, MsmOperatorCommandService>();
            services.AddTransient<IMsmCommonCommandService, MsmCommonCommandService>();
            services.AddTransient<IBookingSaveTransactionService, BookingSaveTransactionService>();
            services.AddTransient<IMsmNotificationSettingCommandService, MsmNotificationSettingCommandService>();
            services.AddTransient<IMsmNotificationSettingQueryService, MsmNotificationSettingQueryService>();
            services.AddTransient<IMsmFunctionAuthQueryService, MsmFunctionAuthQueryService>();
            services.AddTransient<IMsmDetensionSettingsQueryService, MsmDetensionSettingsQueryService>();
            services.AddTransient<IMsmEdiCostQueryService, MsmEdiCostQueryService>();
            services.AddTransient<IMsmForwarderQueryService, MsmForwarderQueryService>();
            services.AddTransient<IMsmShippingLineGroupQueryService, MsmShippingLineGroupQueryService>();
            services.AddTransient<IMsmShippingLineGroupCommandService, MsmShippingLineGroupCommandService>();
            services.AddTransient<IMsmTerminalQueryService, MsmTerminalQueryService>();
            services.AddTransient<IMstPortscheduleQueryService, MstPortscheduleQueryService>();
            services.AddTransient<IMsmHolidayCommandService, MsmHolidayCommandService>();
            services.AddTransient<IMsmEdiCostCommandService, MsmEdiCostCommandService>();
            services.AddTransient<IMsmHolidayQueryService, MsmHolidayQueryService>();
            services.AddTransient<IMsvAdminchangeNotificationNoSeq, MsvAdminchangeNotificationNoSeq>();
            services.AddTransient<IMsmBerthsQueryService, MsmBerthsQueryService>();
            services.AddTransient<IToscstContainerLocationQueryService, ToscstContainerLocationQueryService>();
            services.AddTransient<ICtstWorkResultQueryService, CtstWorkResultQueryService>();
            services.AddTransient<IMsmNaccsTypeChangeQueryService, MsmNaccsTypeChangeQueryService>();
            services.AddTransient<ICyaTransactionService, CyaTransactionService>();
            services.AddTransient<ICycTransactionService, CycTransactionService>();
            services.AddTransient<ICydTransactionService, CydTransactionService>();
            services.AddTransient<ICyoTransactionService, CyoTransactionService>();
            services.AddTransient<IFtrTransactionService, FtrTransactionService>();
            services.AddTransient<IDccTransactionService, DccTransactionService>();
            services.AddTransient<IDcaTransactionService, DcaTransactionService>();
            services.AddTransient<IDcl01TransactionService, Dcl01TransactionService>();
            services.AddTransient<IDcl02TransactionService, Dcl02TransactionService>();
            services.AddTransient<ICclTransactionService, CclTransactionService>();
            services.AddTransient<IPidTransactionService, PidTransactionService>();
            services.AddTransient<IPkkTransactionService, PkkTransactionService>();
            services.AddTransient<IPkiTransactionService, PkiTransactionService>();
            services.AddTransient<IMstEdiMonitorService, MstEdiMonitorService>();
            services.AddTransient<IMsmBitsQueryService, MsmBitsQueryService>();
            services.AddTransient<ICcxTransactionService, CcxTransactionService>();
            services.AddTransient<IMhoTransactionService, MhoTransactionService>();
            services.AddTransient<IMsmGantryCraneQueryService, MsmGantryCraneQueryService>();
            services.AddTransient<ISaiTransactionService, SaiTransactionService>();
            services.AddTransient<IOvsTransactionService, OvsTransactionService>();
            services.AddTransient<IMstEdiMonitorCommandService, MstEdiMonitorCommandService>();
            services.AddTransient<IBookingContainerSaveTransactionService, BookingContainerSaveTransactionService>();
            services.AddTransient<IToscsvYardmapQueryService, ToscsvYardmapQueryService>();
            services.AddTransient<ICstostGateInFTransactionService, CstostGateInFTransactionService>();
            services.AddTransient<ICstostGateOutAccFTransactionService, CstostGateOutAccFTransactionService>();
            services.AddTransient<IMsmPrintersQueryService, MsmPrintersQueryService>();
            services.AddTransient<IMstContainerDemagesQueryService, MstContainerDemagesQueryService>();
            services.AddTransient<IMstContainerDemageDetailsQueryService, MstContainerDemageDetailsQueryService>();
            services.AddTransient<IMsmDamageTypesQueryService, MsmDamageTypesQueryService>();
            services.AddTransient<ICstostGateInCTransactionService, CstostGateInCTransactionService>();
            services.AddTransient<ICstostGateOutAccCTransactionService, CstostGateOutAccCTransactionService>();
            services.AddTransient<ICstostGateOutTransactionService, CstostGateOutTransactionService>();
            services.AddTransient<IClrTransactionService, ClrTransactionService>();
            services.AddTransient<IEmptyContainerSaveTransactionService, EmptyContainerSaveTransactionService>();
            services.AddTransient<IPortScheduleSaveTransactionService, PortScheduleSaveTransactionService>();
            services.AddTransient<IMstPortScheduleGantoryCraneQueryService, MstPortScheduleGantoryCraneQueryService>();
            services.AddTransient<IContainerDamageTransactionService, ContainerDamageTransactionService>();
            services.AddTransient<ICtstWorkScheduleQueryService, CtstWorkScheduleQueryService>();
            services.AddTransient<IMstEirQueryService, MstEirQueryService>();
            services.AddTransient<IMstEirPrintRequestTransactionService, MstEirPrintRequestTransactionService>();
            services.AddTransient<IMstEirDamageQueryService, MstEirDamageQueryService>();
            services.AddTransient<IMsmDrayQueryService, MsmDrayQueryService>();
            services.AddTransient<IImiTransactionService, ImiTransactionService>();
            services.AddTransient<IEdiMfrTransactionService, EdiMfrTransactionService>();
            services.AddTransient<ICybTransactionService, CybTransactionService>();
            services.AddTransient<ICstostGateInETransactionService, CstostGateInETransactionService>();
            services.AddTransient<IContainerInfoAttributesTransactionService, ContainerInfoAttributesTransactionService>();
            services.AddTransient<ICstostGateOutAccETransactionService, CstostGateOutAccETransactionService>();

            services.AddTransient<IPageAccessValidator, PageAccessValidator>();
            services.AddTransient<FileUploader>();
            services.AddTransient<FileDownloader>();
            services.AddTransient<ScrollPositioner>();
            services.AddTransient<ClearInputDataList>();
            return services;
        }

        public static IServiceCollection AddFrameworkServices(this IServiceCollection services)
        {
            services.AddScoped<DialogService>();
            services.AddScoped<NotificationService>();
            services.AddScoped<ContextMenuService>();
            services.AddScoped<TooltipService>();
            return services;
        }
    }
}
