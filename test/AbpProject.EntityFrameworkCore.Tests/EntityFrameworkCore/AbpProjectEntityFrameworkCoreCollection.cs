using Xunit;

namespace AbpProject.EntityFrameworkCore;

[CollectionDefinition(AbpProjectTestConsts.CollectionDefinitionName)]
public class AbpProjectEntityFrameworkCoreCollection : ICollectionFixture<AbpProjectEntityFrameworkCoreFixture>
{

}
