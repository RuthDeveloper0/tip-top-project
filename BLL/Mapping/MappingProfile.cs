using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDTO>();
        CreateMap<CreateCategoryDTO, Category>();
        CreateMap<UpdateCategoryDTO, Category>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<CategorySuggestion, CategorySuggestionDTO>();
        CreateMap<CreateCategorySuggestionDTO, CategorySuggestion>();
        CreateMap<UpdateCategorySuggestionDTO, CategorySuggestion>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Comment, CommentDTO>();
        CreateMap<CreateCommentDTO, Comment>();
        CreateMap<UpdateCommentDTO, Comment>();

        CreateMap<PasswordReset, PasswordResetDTO>();

        CreateMap<Rating, RatingDTO>();
        CreateMap<CreateRatingDTO, Rating>();

        CreateMap<CategorySubscription, SubscriptionDTO>();
        CreateMap<CreateSubscriptionDTO, CategorySubscription>();
        CreateMap<UpdateSubscriptionDTO, CategorySubscription>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Tip, TipDTO>();
        CreateMap<CreateTipDTO, Tip>();
        CreateMap<UpdateTipDTO, Tip>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<TipView, TipViewDTO>();
        CreateMap<CreateTipViewDTO, TipView>();

        // PasswordHash נקבע ב-UserService
        CreateMap<User, UserDTO>();
        CreateMap<RegisterDTO, User>();
        CreateMap<CreateUserDTO, User>();
        CreateMap<UpdateUserDTO, User>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
    }
}