using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Uow;


public class DataSeeder : ITransientDependency, IIdentityDataSeeder
{
    //protected IGuidGenerator GuidGenerator { get; }
    //protected IIdentityRoleRepository RoleRepository { get; }
    //protected IIdentityUserRepository UserRepository { get; }
    //protected ILookupNormalizer LookupNormalizer { get; }
    //protected IdentityUserManager UserManager { get; }
    //protected IdentityRoleManager RoleManager { get; }
    //protected ICurrentTenant CurrentTenant { get; }
    //protected IOptions<IdentityOptions> IdentityOptions { get; }
    private readonly IGuidGenerator _guidGenerator;
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IIdentityUserRepository _userRepository;
    private readonly ILookupNormalizer _lookupNormalizer;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IOptions<IdentityOptions> _identityOptions;
    private readonly IPermissionManager _permissionManager;



    public DataSeeder(
        IGuidGenerator guidGenerator,
        IIdentityRoleRepository roleRepository,
        IIdentityUserRepository userRepository,
        ILookupNormalizer lookupNormalizer,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IOptions<IdentityOptions> identityOptions,
        IPermissionManager permissionManager)
    {
        _guidGenerator = guidGenerator;
        _roleRepository = roleRepository;
        _userRepository = userRepository;
        _lookupNormalizer = lookupNormalizer;
        _userManager = userManager;
        _roleManager = roleManager;
        _identityOptions = identityOptions;
        _permissionManager = permissionManager;
    }

    [UnitOfWork]
    public virtual async Task<IdentityDataSeedResult> SeedAsync(
    string adminEmail, string adminPassword, Guid? tenantId = null, string? adminUserName = null)
    {
        var result = new IdentityDataSeedResult();

        // 1️⃣ Kiểm tra xem user đã tồn tại chưa
        var normalizedEmail = _lookupNormalizer.NormalizeName(adminEmail);
        var adminUser = await _userRepository.FindByNormalizedUserNameAsync(normalizedEmail);
        if (adminUser != null)
        {
            return result; // user đã tồn tại
        }

        // 2️⃣ Tạo admin user
        adminUser = new IdentityUser(
            _guidGenerator.Create(),
            adminUserName,
            adminEmail
        )
        {
            Name = "Admin"

        };

        (await _userManager.CreateAsync(adminUser, adminPassword, validatePassword: false)).CheckErrors();
        result.CreatedAdminUser = true;

        // 3️⃣ Kiểm tra và tạo role
        const string adminRoleName = "Admin";
        var normalizedRoleName = _lookupNormalizer.NormalizeName(adminRoleName);
        var adminRole = await _roleRepository.FindByNormalizedNameAsync(normalizedRoleName);
        if (adminRole == null)
        {
            adminRole = new IdentityRole(
                _guidGenerator.Create(),
                adminRoleName
            )
            {
                IsStatic = true,
                IsPublic = true
            };

            (await _roleManager.CreateAsync(adminRole)).CheckErrors();
            result.CreatedAdminRole = true;
        }

        // 4️⃣ Gán user vào role
        (await _userManager.AddToRoleAsync(adminUser, adminRoleName)).CheckErrors();

        // 5️⃣ Gán permissions cho role
        string[] permissions = new[]
        {
        "AbpProject.Product.Create",
        "AbpProject.Product.Edit",
        "AbpProject.Product.Delete"
        };

        foreach (var permissionName in permissions)
        {
            await _permissionManager.SetForRoleAsync(adminRoleName, permissionName, true);
        }

        return result;
    }

}
