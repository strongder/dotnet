using Volo.Abp.Modularity;

namespace AbpProject;

/* Inherit from this class for your domain layer tests. */
public abstract class AbpProjectDomainTestBase<TStartupModule> : AbpProjectTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
