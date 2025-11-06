namespace AbpProject.Permissions;

public static class AbpProjectPermissions
{
    public const string GroupName = "AbpProject";

    public static class Proudct
    {
        public const string Default = GroupName + ".Product";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string GetPage = Default + ".GetPage";
    }

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
