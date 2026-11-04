using Autofac;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Domain_Repository;

namespace Vertical_Slicing_Architecture.Configuration
{
    public class ApplicationModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            // Register all types implementing interfaces in this assembly (Handlers, Validators, Services)
            builder.RegisterAssemblyTypes(typeof(ApplicationModule).Assembly)
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            // Register Open Generic Repository
            builder.RegisterGeneric(typeof(Repository<,>))
                .As(typeof(IRepository<,>))
                .InstancePerLifetimeScope();

            // Register Base Endpoint and Handler Parameters
            builder.RegisterGeneric(typeof(BaseEndpointParameters<>))
                .AsSelf()
                .InstancePerLifetimeScope();

            builder.RegisterGeneric(typeof(BaseRequestHandlerParameter<,>))
                .AsSelf()
                .InstancePerLifetimeScope();

            builder.RegisterType<BaseEndpointNoRequestParameters>()
                .AsSelf()
                .InstancePerLifetimeScope();

            // Register UserInfoProvider & UserInfo
            builder.RegisterType<UserInfoProvider>()
                .AsSelf()
                .InstancePerLifetimeScope();

            builder.Register(c => c.Resolve<UserInfoProvider>().UserInfo)
                .AsSelf()
                .InstancePerLifetimeScope();
        }
    }
}