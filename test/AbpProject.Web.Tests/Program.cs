using Microsoft.AspNetCore.Builder;
using AbpProject;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("AbpProject.Web.csproj"); 
await builder.RunAbpModuleAsync<AbpProjectWebTestModule>(applicationName: "AbpProject.Web");

public partial class Program
{
}
