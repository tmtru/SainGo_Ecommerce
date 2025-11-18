using Application.Common.UnitOfWork;
using Application.Repository;
using Application.Services;
using Application.Services.Auth;
using Application.Services.Security;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPasswordHashingService, PasswordHasher>();
            services.AddScoped<IProductService, ProductService>();
			services.AddScoped<IProductCategoryService, ProductCategoryService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
			services.AddScoped<IUserAddressService, UserAddressService>();
            services.AddScoped<IUserService, UserService>();
			services.AddScoped<IBrandService, BrandService>();
			services.AddScoped<ICouponService, CouponService>();


		}
	}
}
