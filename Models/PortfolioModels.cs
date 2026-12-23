namespace PortfolioApp.Models
{
    public class ProjectModel
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string[] Technologies { get; set; } = [];
        public string[] Features { get; set; } = [];
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public string Icon { get; set; } = "🚀";
        public string GradientClass { get; set; } = "gradient-blue";
    }

    public class SkillModel
    {
        public string Name { get; set; } = "";
        public int Percentage { get; set; }
        public string Category { get; set; } = "";
        public string Icon { get; set; } = "";
    }

    public class CertificateModel
    {
        public string Title { get; set; } = "";
        public string? ImageFile { get; set; }
        public string? PdfFile { get; set; }
        public string Issuer { get; set; } = "";
        public string Category { get; set; } = "";
        public string? CredentialNote { get; set; }
    }

    public class ExperienceModel
    {
        public string Role { get; set; } = "";
        public string Company { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Location { get; set; } = "";
        public string[] Highlights { get; set; } = [];
        public string Type { get; set; } = "Internship";
    }

    public class AchievementModel
    {
        public string Title { get; set; } = "";
        public string Detail { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Color { get; set; } = "";
    }

    public class ContactFormModel
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
    }

    public class ResumeModel
    {
        public string Title { get; set; } = "";
        public string RoleFocus { get; set; } = "";
        public string Description { get; set; } = "";
        public string FileName { get; set; } = "";
        public string[] Highlights { get; set; } = [];
        public string Badge { get; set; } = "";
        public string Updated { get; set; } = "";
    }

    public class PortfolioViewModel
    {
        public List<ProjectModel> Projects { get; set; } = [];
        public List<SkillModel> Skills { get; set; } = [];
        public List<CertificateModel> Certificates { get; set; } = [];
        public List<ExperienceModel> Experiences { get; set; } = [];
        public List<AchievementModel> Achievements { get; set; } = [];
        public List<ResumeModel> Resumes { get; set; } = [];
    }
}
