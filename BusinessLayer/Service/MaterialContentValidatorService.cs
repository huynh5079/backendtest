using BusinessLayer.DTOs.LessonMaterials;
using BusinessLayer.DTOs.Quiz;
using BusinessLayer.Service.Interface;
using DataLayer.Enum;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Mscc.GenerativeAI;
using System.Text;
using System.Text.Json;
using UglyToad.PdfPig;

namespace BusinessLayer.Service
{
    public class MaterialContentValidatorService : IMaterialContentValidatorService
    {
        private readonly string _geminiApiKey;
        private readonly string _geminiModel;
        private readonly IQuizContentValidatorService _quizValidator;

        private static readonly HashSet<string> DocumentExtensions = new()
        {
            ".pdf", ".docx", ".txt"
        };

        private static readonly HashSet<string> VideoExtensions = new()
        {
            ".mp4", ".mov", ".avi", ".webm", ".mkv"
        };

        private static readonly HashSet<string> ImageExtensions = new()
        {
            ".png", ".jpg", ".jpeg", ".gif"
        };

        private static readonly HashSet<string> AudioExtensions = new()
        {
            ".mp3", ".wav", ".m4a", ".aac"
        };

        public MaterialContentValidatorService(
            IConfiguration config,
            IQuizContentValidatorService quizValidator)
        {
            _geminiApiKey = config["Gemini_Video:ApiKey"]
                ?? throw new InvalidOperationException("Gemini API Key not configured");
            _geminiModel = config["Gemini_Video:Model"] ?? "gemini-2.5-flash";
            _quizValidator = quizValidator;
        }

        public async Task<ValidationResult> ValidateFileAsync(IFormFile file, string expectedSubject, string expectedEducationLevel, CancellationToken ct = default)
        {
            if (file == null || file.Length == 0)
                return new ValidationResult { IsValid = false, ErrorMessage = "File rỗng hoặc không hợp lệ" };

            var extension = Path.GetExtension(file.FileName).ToLower();

            // Route to appropriate validator based on file type
            if (DocumentExtensions.Contains(extension))
                return await ValidateDocumentAsync(file, expectedSubject, expectedEducationLevel, ct);

            if (ImageExtensions.Contains(extension))
                return await ValidateImageAsync(file, ct);

            if (VideoExtensions.Contains(extension))
                return await ValidateVideoAsync(file, expectedSubject, expectedEducationLevel, ct);

            if (AudioExtensions.Contains(extension))
                return await ValidateAudioAsync(file, ct);

            // Unsupported file type
            return new ValidationResult
            {
                IsValid = false,
                Issue = ValidationIssue.UnsupportedFileType,
                ErrorMessage = $"Định dạng file '{extension}' không được hỗ trợ"
            };
        }

        public async Task<ValidationResult> ValidateDocumentAsync(IFormFile file, string expectedSubject, string expectedEducationLevel, CancellationToken ct = default)
        {
            try
            {
                var extension = Path.GetExtension(file.FileName).ToLower();
                
                // Extract text from document
                string textContent = await ExtractTextFromDocumentAsync(file, extension, ct);

                if (string.IsNullOrWhiteSpace(textContent))
                {
                    // Empty document - allow but could be flagged
                    return new ValidationResult { IsValid = true };
                }

                // Use Gemini AI to validate content
                var googleAI = new GoogleAI(_geminiApiKey);
                var model = googleAI.GenerativeModel(_geminiModel);

                var config = new GenerationConfig
                {
                    Temperature = 0.1f,
                    ResponseMimeType = "application/json",
                    MaxOutputTokens = 2048
                };

                var prompt = $@"
Analyze this educational document for:
1. Inappropriate content (violence, offensive language, sexual content, hate speech, drugs)
2. Subject match - Expected: ""{expectedSubject}""
3. Education level match - Expected: ""{expectedEducationLevel}""

RULES:
- Flag if content is NOT about the expected subject (be flexible, related topics are OK)
- Flag if difficulty level doesn't match education level
- Consider context (e.g., ""review basics"" in advanced class is OK)
- Vietnamese education levels: ""Lớp 1"" to ""Lớp 12""

OUTPUT JSON ONLY:
{{
  ""hasInappropriateContent"": <true|false>,
  ""inappropriateReason"": ""<specific reason if true, null otherwise>"",
  ""isSubjectMismatch"": <true|false>,
  ""detectedSubject"": ""<primary subject detected>"",
  ""subjectMismatchReason"": ""<reason if mismatch, null otherwise>"",
  ""isEducationLevelMismatch"": <true|false>,
  ""detectedLevel"": ""<detected education level>"",
  ""levelMismatchReason"": ""<reason if mismatch, null otherwise>"",
  ""isEducational"": <true|false>,
  ""contentSummary"": ""<brief summary in 1-2 sentences>""
}}

DOCUMENT CONTENT:
{textContent}";

                var response = await model.GenerateContent(prompt, config);
                var jsonText = response?.Text?.Trim() ?? "";

                // Clean JSON
                int firstBrace = jsonText.IndexOf('{');
                int lastBrace = jsonText.LastIndexOf('}');
                if (firstBrace >= 0 && lastBrace > firstBrace)
                {
                    jsonText = jsonText.Substring(firstBrace, lastBrace - firstBrace + 1);
                }

                var aiResponse = JsonSerializer.Deserialize<DocumentValidationResponse>(jsonText,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (aiResponse == null)
                    throw new InvalidOperationException("Failed to parse AI response");

                // Check inappropriate content FIRST (highest priority)
                if (aiResponse.HasInappropriateContent)
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Issue = ValidationIssue.InappropriateDocument,
                        ErrorMessage = $"Tài liệu chứa nội dung không phù hợp: {aiResponse.InappropriateReason}"
                    };
                }

                // Check subject mismatch
                if (aiResponse.IsSubjectMismatch)
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Issue = ValidationIssue.SubjectMismatch,
                        ErrorMessage = $"Tài liệu không khớp môn học. Môn mong đợi: {expectedSubject}, phát hiện: {aiResponse.DetectedSubject}. {aiResponse.SubjectMismatchReason}"
                    };
                }

                // Check education level mismatch
                if (aiResponse.IsEducationLevelMismatch)
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Issue = ValidationIssue.EducationLevelMismatch,
                        ErrorMessage = $"Nội dung không phù hợp cấp độ. Cấp độ mong đợi: {expectedEducationLevel}, phát hiện: {aiResponse.DetectedLevel}. {aiResponse.LevelMismatchReason}"
                    };
                }

                return new ValidationResult { IsValid = true };
            }
            catch (Exception ex)
            {
                // Log error but allow upload if AI validation fails
                Console.WriteLine($"Document Validation Error: {ex.Message}");
                return new ValidationResult { IsValid = true };
            }
        }

        public async Task<ValidationResult> ValidateVideoAsync(
            IFormFile file,
            string expectedSubject,
            string expectedEducationLevel,
            CancellationToken ct = default)
        {
            try
            {
                var googleAI = new GoogleAI(_geminiApiKey);
                var model = googleAI.GenerativeModel(Model.Gemini25Flash); // Vision-capable model

                var prompt = $@"
Analyze this educational video for:
1. Inappropriate content (nudity, violence, hate symbols, drugs, alcohol)
2. Subject match - Expected: ""{expectedSubject}""
3. Education level - Expected: ""{expectedEducationLevel}""

OUTPUT JSON ONLY:
{{
  ""isInappropriate"": <true|false>,
  ""reason"": ""<specific reason if inappropriate, null otherwise>"",
  ""isSubjectMismatch"": <true|false>,
  ""detectedSubject"": ""<primary subject>"",
  ""isEducationLevelMismatch"": <true|false>,
  ""detectedLevel"": ""<education level>"",
  ""isEducational"": <true|false>,
  ""contentSummary"": ""<brief description of video content>""
}}";

                // Save video to temp file
                var tempPath = Path.GetTempFileName();
                var extension = Path.GetExtension(file.FileName);
                var videoPath = Path.ChangeExtension(tempPath, extension);

                using (var stream = new FileStream(videoPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream, ct);
                }

                try
                {
                    // Create request with video
                    var request = new GenerateContentRequest(prompt);
                    request.GenerationConfig = new GenerationConfig
                    {
                        Temperature = 0.1f,
                        ResponseMimeType = "application/json"
                    };
                    await request.AddMedia(videoPath);

                    var response = await model.GenerateContent(request);
                    var jsonText = response?.Text?.Trim() ?? "";

                    // Clean JSON
                    int firstBrace = jsonText.IndexOf('{');
                    int lastBrace = jsonText.LastIndexOf('}');
                    if (firstBrace >= 0 && lastBrace > firstBrace)
                    {
                        jsonText = jsonText.Substring(firstBrace, lastBrace - firstBrace + 1);
                    }

                    var aiResponse = JsonSerializer.Deserialize<VideoValidationResponse>(jsonText,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (aiResponse == null)
                        throw new InvalidOperationException("Failed to parse video validation response");

                    // Check inappropriate content
                    if (aiResponse.IsInappropriate)
                    {
                        return new ValidationResult
                        {
                            IsValid = false,
                            Issue = ValidationIssue.InappropriateVideo,
                            ErrorMessage = $"Video chứa nội dung không phù hợp: {aiResponse.Reason}"
                        };
                    }

                    // Check subject mismatch
                    if (aiResponse.IsSubjectMismatch)
                    {
                        return new ValidationResult
                        {
                            IsValid = false,
                            Issue = ValidationIssue.SubjectMismatch,
                            ErrorMessage = $"Video không khớp môn học. Môn mong đợi: {expectedSubject}, phát hiện: {aiResponse.DetectedSubject}"
                        };
                    }

                    // Check education level mismatch
                    if (aiResponse.IsEducationLevelMismatch)
                    {
                        return new ValidationResult
                        {
                            IsValid = false,
                            Issue = ValidationIssue.EducationLevelMismatch,
                            ErrorMessage = $"Video không phù hợp cấp độ. Cấp độ mong đợi: {expectedEducationLevel}, phát hiện: {aiResponse.DetectedLevel}"
                        };
                    }

                    return new ValidationResult { IsValid = true };
                }
                finally
                {
                    // Clean up temp file
                    if (File.Exists(videoPath))
                    {
                        File.Delete(videoPath);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but allow if AI validation fails
                Console.WriteLine($"Video Validation Error: {ex.Message}");
                return new ValidationResult { IsValid = true };
            }
        }

        public async Task<ValidationResult> ValidateImageAsync(IFormFile file, CancellationToken ct = default)
        {
            // Delegate to existing quiz validator for images
            return await _quizValidator.ValidateImageAsync(file, ct);
        }

        private async Task<ValidationResult> ValidateAudioAsync(IFormFile file, CancellationToken ct = default)
        {
            // For audio files, just check basic properties (extension already validated)
            // Full audio content analysis would require speech-to-text + validation
            // For now, we allow audio files if they pass extension check
            return new ValidationResult { IsValid = true };
        }

        private async Task<string> ExtractTextFromDocumentAsync(IFormFile file, string extension, CancellationToken ct)
        {
            if (extension == ".txt")
            {
                using var reader = new StreamReader(file.OpenReadStream());
                return await reader.ReadToEndAsync(ct);
            }
            else if (extension == ".docx")
            {
                using var stream = file.OpenReadStream();
                using var doc = WordprocessingDocument.Open(stream, false);
                var body = doc.MainDocumentPart?.Document?.Body;
                if (body == null)
                    throw new InvalidOperationException("Không thể đọc nội dung DOCX");

                var text = new StringBuilder();
                foreach (var paragraph in body.Elements<Paragraph>())
                {
                    text.AppendLine(paragraph.InnerText);
                }
                return text.ToString();
            }
            else if (extension == ".pdf")
            {
                using var stream = file.OpenReadStream();
                using var pdfDocument = PdfDocument.Open(stream);

                var text = new StringBuilder();
                foreach (var page in pdfDocument.GetPages())
                {
                    text.AppendLine(page.Text);
                }
                return text.ToString();
            }

            return string.Empty;
        }
    }
}
