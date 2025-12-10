namespace BusinessLayer.DTOs.LessonMaterials
{
    /// <summary>
    /// AI response for video content validation
    /// </summary>
    public class VideoValidationResponse
    {
        // Inappropriate content check
        public bool IsInappropriate { get; set; }
        public string? Reason { get; set; }
        
        // Subject validation
        public bool IsSubjectMismatch { get; set; }
        public string? DetectedSubject { get; set; }
        
        // Education level validation
        public bool IsEducationLevelMismatch { get; set; }
        public string? DetectedLevel { get; set; }
        
        // Additional info
        public bool IsEducational { get; set; }
        public string? ContentSummary { get; set; }
    }
}
