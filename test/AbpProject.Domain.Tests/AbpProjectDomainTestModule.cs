using Volo.Abp.Modularity;

namespace AbpProject;

[DependsOn(
    typeof(AbpProjectDomainModule),
    typeof(AbpProjectTestBaseModule)
)]
public class AbpProjectDomainTestModule : AbpModule
{

}
