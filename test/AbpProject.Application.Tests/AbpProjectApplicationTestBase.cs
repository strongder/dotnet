using Volo.Abp.Modularity;

namespace AbpProject;

public abstract class AbpProjectApplicationTestBase<TStartupModule> : AbpProjectTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
