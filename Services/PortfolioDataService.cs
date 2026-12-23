using PortfolioApp.Models;

namespace PortfolioApp.Services
{
    public class PortfolioDataService
    {
        public PortfolioViewModel GetPortfolioData()
        {
            return new PortfolioViewModel
            {
                Projects = GetProjects(),
                Skills = GetSkills(),
                Certificates = GetCertificates(),
                Experiences = GetExperiences(),
                Achievements = GetAchievements(),
                Resumes = GetResumes()
            };
        }

        private List<ProjectModel> GetProjects() =>
        [
            new ProjectModel
            {
                Title = "AI-CARE — AI Smart Customer Support System",
                Description = "An enterprise-style, full-stack AI customer support and real-time escalation platform featuring a hybrid ML classifier (TF-IDF + Logistic Regression + regex guardrails), sentiment analysis, priority prediction, JWT authentication, and an admin analytics dashboard.",
                Technologies = ["ASP.NET Core 10", "React 19", "Python Flask", "Scikit-Learn", "MongoDB", "SQL Server"],
                Features = [
                    "Hybrid ML + rule-based intent classification & sentiment analysis",
                    "Multi-turn stateful chatbot with Groq / Gemini AI fallback",
                    "JWT auth, RBAC & automated ticket escalation lifecycle",
                    "Admin dashboard with KPIs, filtering & live ML evaluation metrics"
                ],
                GithubUrl = "https://github.com/Swarupanand05/AI-Smart-Customer-Support",
                LiveUrl = "https://ai-smart-customer-support.vercel.app/",
                Icon = "🤖",
                GradientClass = "gradient-purple"
            },
            new ProjectModel
            {
                Title = "Student Performance Monitoring System (SPMS)",
                Description = "A centralized ASP.NET MVC web application built during my MS .NET internship at SunBeam InfoTech, digitizing academic evaluation across PG Diploma courses with RBAC portals, automated PRN enrollment, deadline-locked grading, and dynamic student rankings.",
                Technologies = ["ASP.NET MVC", "C#", "SQL Server", "HTML/CSS", "JavaScript"],
                Features = [
                    "Role-based portals for Admin, Staff & Students",
                    "Automated 12-digit PRN generation & credential emails",
                    "Strict deadline enforcement for faculty mark entry",
                    "Real-time ranking & digital performance mark sheets"
                ],
                GithubUrl = "https://github.com/Swarupanand05/Student-Performance-Monitoring-System",
                Icon = "📊",
                GradientClass = "gradient-blue"
            },
            new ProjectModel
            {
                Title = "JobFlow AI Agent",
                Description = "A review-first Python CLI automation agent that discovers fresher & intern software roles, scores JD fit, tailors truthful 1-page resumes, generates interview prep guides, and prepares Gmail drafts with recipient verification and prompt-injection defenses.",
                Technologies = ["Python", "SQLite", "Ollama / LLM", "Gmail API", "python-docx"],
                Features = [
                    "Review-first workflow with explicit recipient verification & approval",
                    "Fact-grounded .docx resume tailoring & interview prep generation",
                    "Prompt-injection defenses, schema validation & idempotent send caps",
                    "Automated 5-minute background draft-only scheduling"
                ],
                GithubUrl = "https://github.com/Swarupanand05/jobflow-ai-agent",
                Icon = "🧠",
                GradientClass = "gradient-purple"
            },
            new ProjectModel
            {
                Title = "Nursery Sales & Invoice Management System",
                Description = "A full-stack business management and billing platform for a plant nursery — handling inventory, multi-item orders with automatic stock deduction, dispatch tracking, Marathi/Unicode SMS notifications via Fast2SMS, and an authenticated admin dashboard.",
                Technologies = ["Node.js", "Express.js", "MySQL", "JavaScript", "bcrypt"],
                Features = [
                    "Session-based admin authentication with bcrypt password hashing",
                    "Plant inventory CRUD & multi-item orders with auto stock deduction",
                    "Order dispatch tracking & nursery profile configuration",
                    "Marathi/Unicode SMS notifications via Fast2SMS API"
                ],
                GithubUrl = "https://github.com/Swarupanand05/Nursery-Invoice-Manager",
                LiveUrl = "https://nursery-invoice-manager.vercel.app",
                Icon = "🌱",
                GradientClass = "gradient-teal"
            },
            new ProjectModel
            {
                Title = "Bajbalkar Ropvatika (BRC) Platform",
                Description = "Multi-app agricultural community platform consisting of a Flutter customer Android app, a Flutter agronomist & consultant triage app, and a React + TypeScript real-time administrative web console powered by SignalR, WebRTC, and Firebase.",
                Technologies = ["Flutter", "Dart", "React 18", "TypeScript", "SignalR", "WebRTC", "Firebase"],
                Features = [
                    "Cross-platform Flutter customer app for farmers & growers",
                    "Dedicated Flutter consultant app for agronomist triage",
                    "Real-time React 18 + TypeScript admin console with SignalR",
                    "Live communication & notifications via WebRTC & Firebase"
                ],
                GithubUrl = "https://github.com/Swarupanand05/Bajbalkar-Ropvatica-App-BRC",
                Icon = "📱",
                GradientClass = "gradient-blue"
            },
            new ProjectModel
            {
                Title = "PredictGuard AI — IoT Predictive Maintenance",
                Description = "An AI-based predictive maintenance and motor health monitoring dashboard leveraging vibration analysis (ESP32 + MPU6050 + TinyML) with interactive Recharts visualizations and real-time telemetry backed by Supabase.",
                Technologies = ["React 18", "TypeScript", "Vite", "Tailwind CSS", "Supabase", "TinyML", "ESP32"],
                Features = [
                    "Real-time motor vibration & anomaly monitoring UI",
                    "Interactive health trend visualizations using Recharts",
                    "Supabase backend integration for sensor telemetry",
                    "Designed for ESP32 + MPU6050 + TinyML edge pipelines"
                ],
                GithubUrl = "https://github.com/Swarupanand05/IOT-Project",
                Icon = "📡",
                GradientClass = "gradient-purple"
            }
        ];

        private List<SkillModel> GetSkills() =>
        [
            // Programming Languages
            new SkillModel { Name = "Python", Percentage = 88, Category = "Languages", Icon = "🐍" },
            new SkillModel { Name = "JavaScript", Percentage = 85, Category = "Languages", Icon = "⚡" },
            new SkillModel { Name = "TypeScript", Percentage = 78, Category = "Languages", Icon = "📘" },
            new SkillModel { Name = "C#", Percentage = 84, Category = "Languages", Icon = "🔷" },
            new SkillModel { Name = "Java", Percentage = 80, Category = "Languages", Icon = "☕" },
            new SkillModel { Name = "Dart", Percentage = 75, Category = "Languages", Icon = "🎯" },
            new SkillModel { Name = "C / C++", Percentage = 76, Category = "Languages", Icon = "⚙️" },
            new SkillModel { Name = "HTML / CSS", Percentage = 90, Category = "Languages", Icon = "🎨" },

            // Frameworks & Libraries
            new SkillModel { Name = "ASP.NET Core / MVC", Percentage = 84, Category = "Frameworks", Icon = "🌐" },
            new SkillModel { Name = "React.js", Percentage = 82, Category = "Frameworks", Icon = "⚛️" },
            new SkillModel { Name = "Node.js / Express", Percentage = 82, Category = "Frameworks", Icon = "🟢" },
            new SkillModel { Name = "Flutter", Percentage = 75, Category = "Frameworks", Icon = "📱" },
            new SkillModel { Name = "Spring Boot", Percentage = 74, Category = "Frameworks", Icon = "🍃" },
            new SkillModel { Name = "Pandas / NumPy", Percentage = 85, Category = "Frameworks", Icon = "📊" },
            new SkillModel { Name = "Scikit-Learn / Flask", Percentage = 80, Category = "Frameworks", Icon = "🧪" },
            new SkillModel { Name = "Keras / ML", Percentage = 75, Category = "Frameworks", Icon = "🧠" },

            // Databases
            new SkillModel { Name = "MySQL", Percentage = 83, Category = "Databases", Icon = "🗄️" },
            new SkillModel { Name = "SQL Server", Percentage = 82, Category = "Databases", Icon = "💾" },
            new SkillModel { Name = "MongoDB", Percentage = 78, Category = "Databases", Icon = "🍃" },
            new SkillModel { Name = "Supabase / SQLite", Percentage = 76, Category = "Databases", Icon = "⚡" },

            // Concepts
            new SkillModel { Name = "Machine Learning", Percentage = 82, Category = "AI/ML", Icon = "🤖" },
            new SkillModel { Name = "Deep Learning", Percentage = 74, Category = "AI/ML", Icon = "🧬" },
            new SkillModel { Name = "Generative AI", Percentage = 78, Category = "AI/ML", Icon = "✨" },
            new SkillModel { Name = "NLP / Sentiment", Percentage = 76, Category = "AI/ML", Icon = "💬" },
        ];

        private List<CertificateModel> GetCertificates() =>
        [
            new CertificateModel
            {
                Title = "Full Stack .NET Virtual Internship (Grade O)",
                PdfFile = "EduSkills_AICTE_DotNet_Internship_2026.pdf",
                Issuer = "AICTE × EduSkills",
                Category = "Internship",
                CredentialNote = "8 Weeks · 2026 · Grade \"O\" (Outstanding) · ID: 4108ba27a818eddcc57c"
            },
            new CertificateModel
            {
                Title = "Full Stack .NET With Project Credential",
                PdfFile = "EduSkills_Academy_DotNet_Credential_2026.pdf",
                Issuer = "EduSkills Academy",
                Category = "Internship",
                CredentialNote = "Aug 2026 · ID: 2026-AA52E78229"
            },
            new CertificateModel
            {
                Title = "MS .NET Training & Internship (Grade A)",
                PdfFile = "Internship certificate.pdf",
                Issuer = "SunBeam Infotech, Pune",
                Category = "Internship",
                CredentialNote = "Dec 2025 – Jan 2026 · Grade \"A\""
            },
            new CertificateModel
            {
                Title = "Java Full Stack Internship (8 Weeks)",
                PdfFile = "Course_Certificate_1366752.pdf",
                Issuer = "EduSkills Academy",
                Category = "Internship",
                CredentialNote = "Jun 2026 · ID: 2026-0737F92069"
            },
            new CertificateModel
            {
                Title = "Generative AI Leader Track",
                ImageFile = "FtYG0PER-page-00001.jpg",
                PdfFile = "FtYG0PER.pdf",
                Issuer = "Google Cloud",
                Category = "AI/ML"
            },
            new CertificateModel
            {
                Title = "Generative AI Mastery Workshop",
                PdfFile = "B3JXS7NOZC.pdf",
                Issuer = "OpenAI Academy × NxtWave",
                Category = "AI/ML",
                CredentialNote = "Sep 2025 · GenAI Buildathon"
            },
            new CertificateModel
            {
                Title = "AI for Beginners",
                ImageFile = "356cc3ba-6d1b-403a-9616-a01184bb4fde-page-00001.jpg",
                PdfFile = "356cc3ba-6d1b-403a-9616-a01184bb4fde.pdf",
                Issuer = "HP LIFE / HP Foundation",
                Category = "AI/ML"
            },
            new CertificateModel
            {
                Title = "Getting Started with Artificial Intelligence",
                ImageFile = "GettingStartedwithArtificialIntelligence_Badge20241224-25-xh26ro-page-00001.jpg",
                PdfFile = "GettingStartedwithArtificialIntelligence_Badge20241224-25-xh26ro.pdf",
                Issuer = "IBM SkillsBuild",
                Category = "AI/ML"
            },
            new CertificateModel
            {
                Title = "Java (Basic) Skill Certificate",
                ImageFile = "java_basic certificate-page-00001.jpg",
                PdfFile = "java_basic certificate.pdf",
                Issuer = "HackerRank",
                Category = "Programming"
            },
            new CertificateModel
            {
                Title = "Python for Data Analytics",
                ImageFile = "Swarupanand Popat Bajbalkar.png",
                Issuer = "miTu Skillologies × DKTE",
                Category = "Programming"
            },
            new CertificateModel
            {
                Title = "CSS Training (97.5%)",
                ImageFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_CSS-page-00001.jpg",
                PdfFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_CSS.pdf",
                Issuer = "Spoken Tutorial, IIT Bombay",
                Category = "Web Dev"
            },
            new CertificateModel
            {
                Title = "C Training (92.5%)",
                ImageFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_C-page-00001.jpg",
                PdfFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_C.pdf",
                Issuer = "Spoken Tutorial, IIT Bombay",
                Category = "Programming"
            },
            new CertificateModel
            {
                Title = "C++ Training (77.5%)",
                ImageFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_CPP-page-00001.jpg",
                PdfFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_CPP.pdf",
                Issuer = "Spoken Tutorial, IIT Bombay",
                Category = "Programming"
            },
            new CertificateModel
            {
                Title = "Python 3.4.3 Training (70%)",
                ImageFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_python-page-00001.jpg",
                PdfFile = "SWARUPANAND-BAJBALKAR-Participant-Certificate_python.pdf",
                Issuer = "Spoken Tutorial, IIT Bombay",
                Category = "Programming"
            },
            new CertificateModel
            {
                Title = "The Complete HTML Course",
                ImageFile = "Udemy Complete HTML course-page-00001.jpg",
                PdfFile = "Udemy Complete HTML course.pdf",
                Issuer = "Udemy",
                Category = "Web Dev"
            },
            new CertificateModel
            {
                Title = "Customer Relationship Management",
                ImageFile = "Customer Relationship Management-page-00001.jpg",
                PdfFile = "Customer Relationship Management.pdf",
                Issuer = "NPTEL · IIT Kharagpur",
                Category = "Academic"
            },
            new CertificateModel
            {
                Title = "CodSoft Java Internship Offer Letter",
                ImageFile = "codsoft internship-page-00001.jpg",
                PdfFile = "codsoft internship.pdf",
                Issuer = "CodSoft",
                Category = "Internship"
            },
            new CertificateModel
            {
                Title = "CodeChef Badge",
                ImageFile = "CodeChefBadge.png",
                Issuer = "CodeChef",
                Category = "Competitive"
            },
            new CertificateModel
            {
                Title = "POSTERNOVA-2025",
                ImageFile = "Swarupanand Bajbalkar.png",
                Issuer = "AISA, DKTE CSE-AIML",
                Category = "Competition"
            },
            new CertificateModel
            {
                Title = "CodeQuest Competition",
                ImageFile = "code Quest.jpg",
                Issuer = "AISA, DKTE CSE-AIML",
                Category = "Competition"
            },
            new CertificateModel
            {
                Title = "IPR Awareness Workshop",
                ImageFile = "Bajbalkar Swarupanand Popat.png",
                Issuer = "AICTE IDEA Lab, DKTE",
                Category = "Academic"
            },
            new CertificateModel
            {
                Title = "Ideation Workshop",
                ImageFile = "idea lab participation-page-00001.jpg",
                PdfFile = "idea lab participation.pdf",
                Issuer = "AICTE IDEA Lab, DKTE",
                Category = "Competition"
            },
            new CertificateModel
            {
                Title = "National Science Day Poster Presentation",
                ImageFile = "poster presentation-page-00001.jpg",
                PdfFile = "poster presentation.pdf",
                Issuer = "AICTE IDEA Lab, DKTE",
                Category = "Academic"
            },
        ];

        private List<ExperienceModel> GetExperiences() =>
        [
            new ExperienceModel
            {
                Role = "Full Stack .NET Developer Intern",
                Company = "AICTE – EduSkills Academy",
                Duration = "8 Weeks · Aug 2026",
                Location = "Virtual",
                Type = "Grade \"O\"",
                Highlights = [
                    "Completed 8-week Full Stack .NET Development With Project virtual internship (awarded Grade \"O\" — Outstanding)",
                    "Built full-stack Web APIs with C#, ASP.NET Core, Entity Framework Core & authentication/authorization",
                    "Integrated Angular frontend (components, services, HTTP client & routing) with ASP.NET Core APIs",
                    "Completed capstone E-commerce Platform Development & Text-Based Adventure Engine Implementation projects"
                ]
            },
            new ExperienceModel
            {
                Role = "Java Full Stack Intern",
                Company = "EduSkills Academy",
                Duration = "8 Weeks · Jun 2026",
                Location = "Virtual",
                Type = "Internship",
                Highlights = [
                    "Completed 8-week Java Full Stack program covering Core & Advanced Java",
                    "Built backend modules with Spring Framework, Spring Boot & Hibernate ORM",
                    "Practiced responsive UI with HTML, CSS, Bootstrap, JavaScript & jQuery",
                    "Managed relational data & version control using MySQL and Git"
                ]
            },
            new ExperienceModel
            {
                Role = "MS DotNet Intern",
                Company = "SunBeam InfoTech, Karad",
                Duration = "Dec 2025 – Jan 2026",
                Location = "Karad, Maharashtra (Offline)",
                Type = "Grade \"A\"",
                Highlights = [
                    "Developed Student Performance Monitoring System (SPMS) using ASP.NET MVC",
                    "Implemented RBAC portals, CRUD operations & SQL Server backend",
                    "Evaluated and awarded Grade \"A\" upon completion (10 Dec 2025 – 03 Jan 2026)",
                    "Gained hands-on experience with C#, .NET ecosystem, and enterprise patterns"
                ]
            }
        ];

        private List<AchievementModel> GetAchievements() =>
        [
            new AchievementModel
            {
                Title = "LeetCode Problem Solver",
                Detail = "Solved 75+ algorithmic problems",
                Icon = "⚡",
                Color = "#f59e0b"
            },
            new AchievementModel
            {
                Title = "CodeChef Champion",
                Detail = "100+ problems solved on CodeChef",
                Icon = "🏆",
                Color = "#6c63ff"
            },
            new AchievementModel
            {
                Title = "HackerRank & IIT Bombay Certified",
                Detail = "Java (Basic) on HackerRank + 4 Spoken Tutorial certs (up to 97.5%)",
                Icon = "🎖️",
                Color = "#00d4ff"
            },
            new AchievementModel
            {
                Title = "Google Cloud & OpenAI Academy",
                Detail = "GenAI Leader track & India's Biggest GenAI Buildathon workshop",
                Icon = "✨",
                Color = "#c8f135"
            },
            new AchievementModel
            {
                Title = "Hackathon Participant",
                Detail = "Participated in 5+ national-level hackathons",
                Icon = "🚀",
                Color = "#10b981"
            }
        ];

        private List<ResumeModel> GetResumes() =>
        [
            new ResumeModel
            {
                Title = "AI / ML & Agentic AI Resume",
                RoleFocus = "Python · Agentic AI · LLMs · ASP.NET Core · SQL",
                Description = "Tailored for AI/ML, GenAI, and Python engineering roles. Highlights JobFlow AI, Cognivexa (AI Customer Support), FraudFlow-AI, LangChain, Ollama, TensorFlow, and Scikit-learn.",
                FileName = "Swarupanand_Bajbalkar_AIML_Resume.pdf",
                Highlights = ["Python", "Agentic AI", "LLMs", "LangChain", "Scikit-learn", "ASP.NET Core"],
                Badge = "AI / ML",
                Updated = "Updated Dec 2026"
            },
            new ResumeModel
            {
                Title = "Full-Stack .NET / Software Engineer Resume",
                RoleFocus = "C# · ASP.NET Core · Web API · EF Core · SQL Server · React",
                Description = "Tailored for .NET backend and full-stack software engineering roles. Highlights Cognivexa, FraudFlow-AI, BRC App (ASP.NET Core 10, Redis, SignalR, Flutter), and SunBeam InfoTech internship.",
                FileName = "Swarupanand_Bajbalkar_FullStack_DotNet_Resume.pdf",
                Highlights = ["C#", "ASP.NET Core", "EF Core", "SQL Server", "MongoDB", "React / Flutter"],
                Badge = "Full-Stack .NET",
                Updated = "Updated Dec 2026"
            }
        ];
    }
}
