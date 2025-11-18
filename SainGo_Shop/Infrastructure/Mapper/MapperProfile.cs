using AutoMapper;
using Domain.Entities.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User = Domain.Modals.Users.User;
using DbUser = Infrastructure.Models.User;
using UserToken = Domain.Entities.Users.UserToken;
using DbUserToken = Infrastructure.Models.Usertoken;
using Role = Domain.Modals.Roles.Role;
using DbRole = Infrastructure.Models.Role;
using Infrastructure.Models;
using Domain.Entities.Users;
using Domain.Entities.Product.Enums;
using Domain.Entities.Coupon.Enums;
namespace Infrastructure.Mapper
{
	internal class MapperProfile : Profile
	{
		public MapperProfile()
		{
			CreateMap<DbUser, User>()
		   .ForMember(dest => dest.IsVerified, opt => opt.MapFrom(src => src.IsVerified == 1))
		   .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == 1 ? UserStatus.Inactive : UserStatus.Active))
		   .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))

		   .ReverseMap()
		   .ForMember(dest => dest.IsVerified, opt => opt.MapFrom(src => src.IsVerified ? 1UL : 0UL))
		   .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == UserStatus.Inactive ? 1UL : 0UL));

			CreateMap<DbUserToken, UserToken>()
			.ForMember(dest => dest.IsRevoked, opt => opt.MapFrom(src => src.IsRevoked.HasValue && src.IsRevoked.Value == 1))
			.ReverseMap()
			.ForMember(dest => dest.IsRevoked, opt => opt.MapFrom(src => src.IsRevoked ? 1UL : 0UL));

			CreateMap<DbRole, Role>()
			.ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDelete != null && src.IsDelete == 1UL))
			.ReverseMap()
			.ForMember(dest => dest.IsDelete, opt => opt.MapFrom(src => src.IsDeleted ? 1UL : 0UL))
			.ForMember(dest => dest.Users, opt => opt.Ignore())
			.ForMember(dest => dest.Type, opt => opt.Ignore())
			.ForMember(dest => dest.CreateBy, opt => opt.Ignore())
			.ForMember(dest => dest.UpdateBy, opt => opt.Ignore())
			.ForMember(dest => dest.CreateAt, opt => opt.Ignore())
			.ForMember(dest => dest.LastUpdate, opt => opt.Ignore());

			// --- UserAddress Mapping ---
			CreateMap<Useraddress, UserAddress>()
				.ReverseMap();

			// --- Product Mapping ---
			CreateMap<Infrastructure.Models.Product, Domain.Entities.Product.Product>()
				.ForMember(dest => dest.Unit, opt => opt.MapFrom(src => Enum.Parse<ProductUnit>(src.Unit, true)))
				.ReverseMap()
				.ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit.ToString()))
				.ForMember(dest => dest.Brand, opt => opt.Ignore()); // ❗ Ignore navigation when mapping back


			CreateMap<Infrastructure.Models.Productmaincategory, Domain.Entities.Product.ProductMainCategory>()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
			.ReverseMap()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

			CreateMap<Infrastructure.Models.Productreview, Domain.Entities.Product.ProductReview>()
			.ForMember(dest => dest.IsVerifiedPurchase, opt => opt.MapFrom(src => src.IsVerifiedPurchase ?? false))
			.ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (byte)src.Rating))
			.ReverseMap()
			.ForMember(dest => dest.IsVerifiedPurchase, opt => opt.MapFrom(src => src.IsVerifiedPurchase))
			.ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (sbyte)src.Rating));

			CreateMap<Infrastructure.Models.Productsubcategory, Domain.Entities.Product.ProductSubCategory>()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
			.ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder ?? 0))
			.ReverseMap()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
			.ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder));

			CreateMap<Infrastructure.Models.Productvariant, Domain.Entities.Product.ProductVariant>()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
			.ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder ?? 0))
			.ForMember(dest => dest.PriceAdjustment, opt => opt.MapFrom(src => src.PriceAdjustment ?? 0m))
			.ReverseMap()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
			.ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder))
			.ForMember(dest => dest.PriceAdjustment, opt => opt.MapFrom(src => src.PriceAdjustment));


			// --- Brand Mapping ---
			CreateMap<Infrastructure.Models.Brand, Domain.Entities.Information.Brand>()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
			.ReverseMap()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

			// --- Cart Mapping ---
			// Cart Mapping
			CreateMap<Infrastructure.Models.Cart, Domain.Entities.Cart.Cart>()
				.ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Cartitems))
				.ReverseMap()
				.ForMember(dest => dest.Cartitems, opt => opt.MapFrom(src => src.Items))
				.ForMember(dest => dest.User, opt => opt.Ignore())
				.ForMember(dest => dest.Store, opt => opt.Ignore());
			// CartItem Mapping
			CreateMap<Infrastructure.Models.Cartitem, Domain.Entities.Cart.CartItem>()
				.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
				.ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product.ThumbnailUrl)) // hoặc ImageUrl nếu đúng hơn
				.ReverseMap()
				.ForMember(dest => dest.Cart, opt => opt.Ignore())
				.ForMember(dest => dest.Product, opt => opt.Ignore())
				.ForMember(dest => dest.ProductVariant, opt => opt.Ignore());



			// --- Store Mapping ---
			CreateMap<Infrastructure.Models.Store, Domain.Entities.Store.Store>()
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false))
			.ForMember(dest => dest.IsVerified, opt => opt.MapFrom(src => src.IsVerified ?? false))
			.ReverseMap();

			// --- Coupon Mapping ---
			CreateMap<Infrastructure.Models.Coupon, Domain.Entities.Coupon.Coupon>()
			.ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<CouponType>(src.Type, true)))
			.ForMember(dest => dest.ApplicableTo, opt => opt.MapFrom(src => Enum.Parse<CouponApplicableTo>(src.ApplicableTo, true)))
			.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive ?? false)) // bool? -> bool
			.ReverseMap()
			.ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
			.ForMember(dest => dest.ApplicableTo, opt => opt.MapFrom(src => src.ApplicableTo.ToString()))
			.ForMember(dest => dest.Couponapplicabilities, opt => opt.Ignore())
			.ForMember(dest => dest.Usercoupons, opt => opt.Ignore());

			CreateMap<Infrastructure.Models.Couponapplicability, Domain.Entities.Coupon.CouponApplicability>()
			.ForMember(dest => dest.ItemType, opt => opt.Ignore())
			.ReverseMap()
			.ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.ItemType.ToString()))
			.ForMember(dest => dest.Coupon, opt => opt.Ignore());

			CreateMap<Infrastructure.Models.Usercoupon, Domain.Entities.Coupon.UserCoupon>()
				.ReverseMap();

			// Mapping cho Inventory
			CreateMap<Infrastructure.Models.Inventory, Domain.Entities.Inventory.Inventory>()
				.ForMember(dest => dest.Product, opt => opt.Ignore()) // Bỏ qua các navigation properties không cần thiết trong Domain model nếu không dùng
				.ForMember(dest => dest.ProductVariant, opt => opt.Ignore())
				.ForMember(dest => dest.Store, opt => opt.Ignore())
				.ReverseMap();


			//Mapping Order
			CreateMap<Infrastructure.Models.Order, Domain.Entities.Order.Order>()
			.ForMember(dest => dest.Orderitems, opt => opt.MapFrom(src => src.Orderitems))
			.ReverseMap();

			CreateMap<Infrastructure.Models.Orderitem, Domain.Entities.Order.OrderItem>()
				.ReverseMap();

			CreateMap<Infrastructure.Models.Orderstatus, Domain.Entities.Order.OrderStatus>()
				.ReverseMap();

			//Mapping banner
			CreateMap<Infrastructure.Models.Banner, Domain.Entities.Settings.Banner>()
				.ReverseMap();

			//Mapping Transaction
			CreateMap<Infrastructure.Models.Transaction, Domain.Entities.Order.TransactionD>()
				.ReverseMap();


			CreateMap<Infrastructure.Models.Useremailverificationtoken, Domain.Entities.Users.UserEmailToken>()
				.ReverseMap();

		}

	}
}
