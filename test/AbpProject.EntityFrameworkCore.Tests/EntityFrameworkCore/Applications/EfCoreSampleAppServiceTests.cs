using AbpProject.Samples;
using Xunit;

namespace AbpProject.EntityFrameworkCore.Applications;

[Collection(AbpProjectTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AbpProjectEntityFrameworkCoreTestModule>
{

}
