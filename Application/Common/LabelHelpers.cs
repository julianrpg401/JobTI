using Core.Enums;

namespace Application.Common
{
    public static class WorkModeHelper
    {
        public static string GetLabel(WorkMode mode) => mode switch
        {
            WorkMode.Remote => "Remota",
            WorkMode.OnSite => "Presencial",
            WorkMode.Hybrid => "Híbrida",
            _ => mode.ToString()
        };
    }

    public static class ApplicationStatusHelper
    {
        public static string GetLabel(ApplicationStatus status) => status switch
        {
            ApplicationStatus.Applied => "Postulada",
            ApplicationStatus.CvViewed => "CV visto",
            ApplicationStatus.InProcess => "En proceso",
            ApplicationStatus.Interview => "Entrevista",
            ApplicationStatus.Finalist => "Finalista",
            ApplicationStatus.Discarded => "Descartada",
            _ => status.ToString()
        };
    }

    public static class SalaryHelper
    {
        public static string GetLabel(decimal? salary, CurrencyCode currency) =>
            salary.HasValue
                ? $"Salario aprox: {salary.Value:N0} {currency}"
                : "Salario por convenir";
    }
}
