using Autofac;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Domain_Repository;

namespace Vertical_Slicing_Architecture.Configuration
{
    public class ApplicationModule : Module
    {
        protected override void Load(
            ContainerBuilder builder)
        {
            // Assembly Registration

            builder.RegisterAssemblyTypes(
                    typeof(ApplicationModule).Assembly)
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();


            // Generic Repository

            builder.RegisterGeneric(typeof(Repository<,>))
                .As(typeof(IRepository<,>))
                .InstancePerLifetimeScope();


            // Base Endpoint Parameters

            builder.RegisterGeneric(
                    typeof(BaseEndpointParameters<>))
                .AsSelf()
                .InstancePerLifetimeScope();


            // Base Handler Parameters

            builder.RegisterGeneric(
                    typeof(BaseRequestHandlerParameter<,>))
                .AsSelf()
                .InstancePerLifetimeScope();


            // Endpoints Without Request

            builder.RegisterType<
                    BaseEndpointNoRequestParameters>()
                .AsSelf()
                .InstancePerLifetimeScope();


            // User Info Provider

            builder.RegisterType<UserInfoProvider>()
                .AsSelf()
                .InstancePerLifetimeScope();

            builder.Register(
                    c => c.Resolve<UserInfoProvider>().UserInfo)
                .AsSelf()
                .InstancePerLifetimeScope();
        }
    }
}