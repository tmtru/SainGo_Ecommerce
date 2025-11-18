using Application.Common.Pagination;
using Application.Common.UnitOfWork;
using Application.Repositories;
using Application.Repository;
using Application.Services.Common;
using Application.Services.ImgService;
using Application.Services.OrderServices;
using Application.Services.Security;
using Infrastructure.BackgroundServices;
using Infrastructure.Data;
using Infrastructure.Mapper;
using Infrastructure.Repositories;
using Infrastructure.Services.ImageServices;
using Infrastructure.Services.OrderServices.EmailService;
using Infrastructure.Services.OrderServices.PaymentService;
using Infrastructure.Services.OrderServices.ShippingService;
using Infrastructure.Services.Pagination;
using Infrastructure.Services.Security;
using Infrastructure.Services.Token;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserTokenRepository, UserTokenRepository>();
            services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<ILogErrorRepository, LogMessRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
			services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<IInventoryRepository, InventoryRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
			services.AddScoped<IUserDetailsRepository, UserDetailsRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IBrandRepository,  BrandRepository>();
            services.AddScoped<ICouponRepository, CouponRepository>();
			services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IUserEmailVerificationTokenRepository, UserEmailVerificationTokenRepository>();

			services.AddScoped<ICookieService, CookieService>();
            services.AddAutoMapper(typeof(MapperProfile).Assembly);
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IImageService, ImageService>();
			services.Configure<GhnConfig>(config.GetSection("GhnConfig"));
			services.AddHttpClient<IShippingProvider, GhnShippingProvider>();
			services.Configure<EmailSettings>(config.GetSection("Email"));
			services.AddTransient<IEmailService, EmailService>();
			services.Configure<MomoOptions>(config.GetSection("MomoAPI"));
			services.AddHttpClient<IMomoPaymentService, MomoPaymentService>();



			services.AddHostedService<ExpiredOrderCleanupService>();

		}
	}
}
