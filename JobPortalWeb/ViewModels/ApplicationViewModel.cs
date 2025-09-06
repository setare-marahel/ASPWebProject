namespace JobPortalWeb.ViewModels
{
    public class ApplicationViewModel
    {
        public int JobId { get; set; }   
        public string JobTitle { get; set; }   
        public IFormFile ResumeFile { get; set; }  
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
