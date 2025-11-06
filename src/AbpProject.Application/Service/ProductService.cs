// ProductService.cs
using AppProduct.dtos.Products;
using AppProduct.Dtos;
using AppProduct.Entity;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Repositories;

namespace AppProduct.Service
{
    [Authorize]
    public class ProductService : CommonService<Product, long, ProductDto, CreateProductDto, CreateProductDto>
    {
        public ProductService(IRepository<Product, long> repository, IPermissionChecker permissionChecker)
            : base(repository, permissionChecker)
        {
        }

        // Override để check permission thực tế
        protected override async Task CheckCreatePolicyAsync()
        {
            if (!await _permissionChecker.IsGrantedAsync("AbpProject.Product.Create"))
            {
                throw new AbpAuthorizationException("Bạn không có quyền tạo sản phẩm");
            }
        }

        protected override async Task CheckUpdatePolicyAsync()
        {
            if (!await _permissionChecker.IsGrantedAsync("AbpProject.Product.Update"))
            {
                throw new AbpAuthorizationException("Bạn không có quyền cập nhật sản phẩm");
            }
        }

        protected override async Task CheckDeletePolicyAsync()
        {
            if (!await _permissionChecker.IsGrantedAsync("AbpProject.Product.Delete"))
            {
                throw new AbpAuthorizationException("Bạn không có quyền xóa sản phẩm");
            }
        }

        protected override async Task CheckGetPolicyAsync()
        {
            if (!await _permissionChecker.IsGrantedAsync("AbpProject.Product.Get"))
            {
                throw new AbpAuthorizationException("Bạn không có quyền xem sản phẩm");
            }
        }

        protected override async Task CheckGetListPolicyAsync()
        {
            if (!await _permissionChecker.IsGrantedAsync("AbpProject.Product.GetList"))
            {
                throw new AbpAuthorizationException("Bạn không có quyền xem danh sách sản phẩm");
            }
        }
    }
}
