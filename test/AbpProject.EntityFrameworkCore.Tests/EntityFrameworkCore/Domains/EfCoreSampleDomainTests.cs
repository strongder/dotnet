using AbpProject.Samples;
using Xunit;

namespace AbpProject.EntityFrameworkCore.Domains;

[Collection(AbpProjectTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AbpProjectEntityFrameworkCoreTestModule>
{

}
