using TEC_WMSAPI.Services;
using TEC_WMSAPI.Services.TEC_WMSAPI.Services;

namespace TEC_WMSAPI.ServiceRegistration
{
    public static class AppConfig
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IGatePassService, GatePassService>();
            services.AddScoped<IGRNBasedSTController, GRNBasedSTService>();
            services.AddScoped<IPicklistSTService,PickListSTService>();
            services.AddScoped<IPackagingService, PackagingService>();
            services.AddScoped<IPackagingService, PackagingService>();
            services.AddScoped<IWarehouseService, WarehouseService>();
            services.AddScoped<IOutwardService, OutwardService>();
            services.AddScoped<IDeviceService,DeviceService>();
            services.AddScoped<IFloorService, FloorService>();
            services.AddScoped<ILayerService, LayerService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IBinService, BinService>();
            services.AddScoped<IGINService, GinService>();
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
