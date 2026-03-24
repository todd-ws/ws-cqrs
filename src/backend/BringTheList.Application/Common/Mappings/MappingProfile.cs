using AutoMapper;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Application.Projects.DTOs;
using BringTheList.Application.Tags.DTOs;
using BringTheList.Application.Blog.DTOs;
using BringTheList.Application.Identity.DTOs;
using BringTheList.Application.Admin.DTOs;
using BringTheList.Domain.Entities;

namespace BringTheList.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Tasks
        CreateMap<TodoTask, TodoTaskDto>()
            .ForMember(d => d.DueDate, opt => opt.MapFrom(s => s.DueDate != null ? s.DueDate.Date : (DateTime?)null))
            .ForMember(d => d.DueDateHasTime, opt => opt.MapFrom(s => s.DueDate != null && s.DueDate.HasTime))
            .ForMember(d => d.EstimatedMinutes, opt => opt.MapFrom(s => s.EstimatedTime != null ? s.EstimatedTime.Minutes : (int?)null))
            .ForMember(d => d.Tags, opt => opt.MapFrom(s => s.Tags.Select(t => t.Tag)));
        CreateMap<Subtask, SubtaskDto>();
        CreateMap<TaskComment, TaskCommentDto>();
        CreateMap<TaskActivity, TaskActivityDto>();

        // Projects
        CreateMap<Project, ProjectDto>();
        CreateMap<Section, SectionDto>();

        // Tags
        CreateMap<Tag, TagDto>()
            .ForMember(d => d.Color, opt => opt.MapFrom(s => s.Color.HexCode));

        // Blog
        CreateMap<BlogPost, BlogPostDto>()
            .ForMember(d => d.SeoMetaTitle, opt => opt.MapFrom(s => s.Seo.MetaTitle))
            .ForMember(d => d.SeoMetaDescription, opt => opt.MapFrom(s => s.Seo.MetaDescription))
            .ForMember(d => d.SeoKeywords, opt => opt.MapFrom(s => s.Seo.Keywords));
        CreateMap<BlogCategory, BlogCategoryDto>();
        CreateMap<BlogComment, BlogCommentDto>();

        // Users
        CreateMap<UserProfile, UserProfileDto>();
        CreateMap<UserProfile, UserManagementDto>();
    }
}
