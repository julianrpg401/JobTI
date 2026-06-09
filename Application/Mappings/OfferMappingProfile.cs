using Application.Features.Recruiter;
using Core.Entities;
using MappShark;

namespace Application.Mappings
{
    /// <summary>
    /// Mapea CreateOfferCommand → JobOffer usando MappShark.
    /// Los campos con nombre idéntico se mapean por nombre automáticamente.
    /// ForMember aplica Trim() a los campos de texto libre.
    /// </summary>
    public class OfferMappingProfile : MappSharkProfile
    {
        public OfferMappingProfile()
        {
            CreateMap<CreateOfferCommand, JobOffer>()
                .ForMember(o => o.JobTitle, cmd => cmd.JobTitle.Trim())
                .ForMember(o => o.Description, cmd => cmd.Description.Trim());
            // StartDate, EndDate, Currency, Salary, WorkMode, Country → mapeados por nombre automáticamente
            // RecruiterId y SkillTags no se mapean aquí (se asignan manualmente en el handler)
        }
    }
}
