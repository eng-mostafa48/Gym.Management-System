using AutoMapper;
using Gym.Management_System.Entities;
using Gym.Management_System.Entities.Enums;
using Gym.Management_System.ViewModels.MemberViewModels;
using Gym.Management_System.ViewModels.PlanViewModels;
using Gym.Management_System.ViewModels.TrainerViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Management_System.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            _Mapping();
        }

        private void _Mapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.ToString()))
               .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DOB.ToShortDateString()))
               .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
               .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.StartDate).FirstOrDefault().ToShortDateString()))
               .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.EndDate).FirstOrDefault().ToShortDateString()))
               .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Status).FirstOrDefault()));

            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, updatePlanViewModel>();

            CreateMap<CreateMemberViewModel, Member>()
                 .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                 {
                     Street = src.Street,
                     City = src.City,
                     BuildingNumber = src.BuildingNumber
                 }));

            CreateMap<Member, updateMemberViewModel>()
              .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
              .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
              .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<updateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber= src.BuildingNumber;
                    dest.Address.Street= src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DOB.ToShortDateString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()));


            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    Street = src.Street,
                    City = src.City,
                    BuildingNumber = src.BuildingNumber
                }))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialty));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

        }
    }
}
