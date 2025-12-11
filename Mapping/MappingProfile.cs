using AutoMapper;
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;

namespace Leave_Management_System.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> ViewModel
            CreateMap<LeaveRequest, LeaveRequestViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status ?? string.Empty))
    // Feedback may be null on the entity
    .ForMember(dest => dest.Feedback, opt => opt.MapFrom(src => src.Feedback ?? string.Empty))              // Guard navigation properties (User may be null)
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.User != null ? src.User.EmployeeId ?? string.Empty : string.Empty))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName ?? string.Empty : string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email ?? string.Empty : string.Empty))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.User != null && src.User.Role != null ? src.User.Role.Name ?? string.Empty : string.Empty))
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType != null ? src.LeaveType.Name ?? string.Empty : string.Empty));

            // ViewModel -> Entity (for creating new requests)
            CreateMap<LeaveRequestViewModel, LeaveRequest>()
        .ForMember(dest => dest.UserId, opt => opt.Ignore())       // handled by controller/service
        .ForMember(dest => dest.LeaveTypeId, opt => opt.Ignore()) // handled by controller/service
        .ForMember(dest => dest.Feedback, opt => opt.Ignore());
            // User -> UpdateProfileViewModel
            CreateMap<User, UpdateProfileViewModel>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role != null ? src.Role.Name ?? string.Empty : string.Empty));

            // UpdateProfileViewModel -> User
            CreateMap<UpdateProfileViewModel, User>()
                .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.FullName))
                .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Email))
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.Email));
        }
    }
}