namespace BusinessLayer.DTOs.LessonMaterials
{
    /// <summary>
    /// AI response for document content validation (PDF, DOCX, TXT)
    /// </summary>
    public class DocumentValidationResponse
    {
        // Inappropriate content check
        public bool HasInappropriateContent { get; set; }
        public string? InappropriateReason { get; set; }
        
        // Subject validation
        public bool IsSubjectMismatch { get; set; }
        public string? DetectedSubject { get; set; }
        public string? SubjectMismatchReason { get; set; }
        
        // Education level validation
        public bool IsEducationLevelMismatch { get; set; }
        public string? DetectedLevel { get; set; }
        public string? LevelMismatchReason { get; set; }
        
        // Additional info
        public bool IsEducational { get; set; }
        public string? ContentSummary { get; set; }
    }
}
