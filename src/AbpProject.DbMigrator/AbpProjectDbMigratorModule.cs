using AbpProject.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AbpProject.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpProjectEntityFrameworkCoreModule),
    typeof(AbpProjectApplicationContractsModule)
)]
public class AbpProjectDbMigratorModule : AbpModule
{
}
