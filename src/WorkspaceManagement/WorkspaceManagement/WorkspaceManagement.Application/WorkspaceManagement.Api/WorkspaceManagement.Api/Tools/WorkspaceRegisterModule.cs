using Autofac;
using System.Reflection;

namespace WorkspaceManagement.Api.Tools
{
    public class WorkspaceRegisterModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<JwtBearerEventsExtend>();
            var serviceAssembly = Assembly.Load("WorkspaceManagement.Service");
            builder.RegisterAssemblyTypes(serviceAssembly)
           .Where(
                t => {
                    return t.Name.EndsWith("Service");
                }
                )
           .AsImplementedInterfaces().InstancePerDependency();


            var reposirotyAssembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + "WorkspaceManagement.SqlRepository.dll");
            builder.RegisterAssemblyTypes(reposirotyAssembly)
           .Where(
                t => t.Name.EndsWith("Repository")
                )
           .AsImplementedInterfaces().InstancePerDependency();

        }
    }
}
