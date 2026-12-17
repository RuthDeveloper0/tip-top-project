using BLL.Mapping;
using DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BLL.Services;

public static class ServiceExtensions
{
    public static IServiceCollection AddBllServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        // Repositories
        services.AddScoped<ICategoriesRepository, CategoriesRepository>();
        services.AddScoped<ICategorySubscriptionRepository, CategorySubscriptionRepository>();
        services.AddScoped<ICategorySuggestionRepository, CategorySuggestionRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IPasswordResetsRepository, PasswordResetsRepository>();
        services.AddScoped<IRatingsRepository, RatingsRepository>();
        services.AddScoped<ITipsRepository, TipsRepository>();
        services.AddScoped<ITipViewsRepository, TipViewsRepository>();
        services.AddScoped<IUsersRepository, UsersRepository>();

        // Services
        services.AddScoped<IMediaService, MediaService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<IResetPasswordService, ResetPasswordService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<ISuggestionCategoryService, SuggestionCategoryService>();
        services.AddScoped<ITipService, TipService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IViewTipService, ViewTipService>();

        return services;
    }
}