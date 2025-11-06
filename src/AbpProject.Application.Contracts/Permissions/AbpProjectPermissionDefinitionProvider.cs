using AbpProject.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace AbpProject.Permissions;

public class AbpProjectPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AbpProjectPermissions.GroupName);

        var product = myGroup.AddPermission(AbpProjectPermissions.Proudct.Default, L("Permission:Product"));
        product.AddChild(AbpProjectPermissions.Proudct.Create, L("Permission:Product.Create"));
        product.AddChild(AbpProjectPermissions.Proudct.Edit, L("Permission:Product.Edit"));
        product.AddChild(AbpProjectPermissions.Proudct.Delete, L("Permission:Product.Delete"));
        product.AddChild(AbpProjectPermissions.Proudct.GetPage, L("Permission:Product.GetPage"));

    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpProjectResource>(name);
    }
}
