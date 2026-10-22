using System;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.AI
{
    /// <summary>
    /// [E9-01] Cấu hình Nhà cung cấp dịch vụ AI (Gemini, OpenAI, FPT AI, Vbee, Sandbox/Mock)
    /// </summary>
    public class AIProviderConfigModel
    {
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; }
        public string ProviderName { get; set; }
        public string ProviderType { get; set; } // LLM, TTS, STT, OCR
        public string ApiKey { get; set; }
        public string ApiEndpoint { get; set; }
        public string ModelName { get; set; }
        public int MaxTokens { get; set; }
        public decimal Temperature { get; set; }
        public string VoiceCode { get; set; }
        public decimal AudioSpeed { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// [E9-02] Cache tệp âm thanh đọc tự động (Text-to-Speech)
    /// </summary>
    public class AIAudioCacheModel
    {
        public long CacheId { get; set; }
        public string ContentHash { get; set; }
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string Title { get; set; }
        public string AudioFilePath { get; set; }
        public string VoiceName { get; set; }
        public int DurationSeconds { get; set; }
        public long FileSizeBytes { get; set; }
        public int PlayCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// [E9-05] Từ điển từ ngữ nhạy cảm / tiêu cực
    /// </summary>
    public class AISensitiveWordModel
    {
        public int WordId { get; set; }
        public string Keyword { get; set; }
        public string Category { get; set; }
        public int SeverityLevel { get; set; }
        public string SuggestedCorrection { get; set; }
    }

    /// <summary>
    /// [E9-09] Mục dữ liệu tri thức nội bộ phục vụ RAG cho Chatbot
    /// </summary>
    public class AIKnowledgeItemModel
    {
        public int KnowledgeId { get; set; }
        public string SourceType { get; set; } // TTHC, VANBAN, NGANSACH, QUYHOACH, NEWS
        public int SourceId { get; set; }
        public string TopicTitle { get; set; }
        public string SummaryContent { get; set; }
        public string KeyDetails { get; set; }
        public string Keywords { get; set; }
        public string DirectUrl { get; set; }
        public int RelevanceScore { get; set; }
    }

    /// <summary>
    /// [E9-04..07] Yêu cầu phân tích văn bản AI (Kiểm tra chính tả, Rà soát nhạy cảm, Tóm tắt Sapo, Gợi ý Tag SEO)
    /// </summary>
    public class AITextAnalysisRequest
    {
        public string TextContent { get; set; }
        public string AnalysisType { get; set; } // ALL, SPELLCHECK, MODERATION, SUMMARIZE, AUTOTAG
        public int MaxSummaryLength { get; set; } = 250;
        public int MaxTags { get; set; } = 5;
    }

    /// <summary>
    /// [E9-04..07] Kết quả phân tích văn bản AI
    /// </summary>
    public class AITextAnalysisResponse
    {
        public bool Success { get; set; }
        public string ProviderUsed { get; set; }
        public int ProcessingTimeMs { get; set; }

        // [E9-04] Kiểm tra chính tả
        public string CorrectedText { get; set; }
        public List<string> SpellingErrorsFound { get; set; } = new List<string>();

        // [E9-05] Rà soát nhạy cảm
        public bool IsContentSafe { get; set; } = true;
        public List<AISensitiveWordModel> Violations { get; set; } = new List<AISensitiveWordModel>();

        // [E9-06] Gợi ý Tag SEO
        public List<string> SuggestedTags { get; set; } = new List<string>();

        // [E9-07] Tóm tắt tự động
        public string SummarySapo { get; set; }

        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// [E9-08] Yêu cầu & Kết quả bóc tách văn bản PDF / Công báo (OCR Doc Intelligence)
    /// </summary>
    public class AIOcrExtractResponse
    {
        public bool Success { get; set; }
        public string DocNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public string IssuingAgency { get; set; }
        public string Signer { get; set; }
        public string DocumentTitle { get; set; }
        public string SummaryContent { get; set; }
        public string ProcessingNote { get; set; }
    }

    /// <summary>
    /// [E9-09] Phiên hội thoại & Tin nhắn Chatbot Trợ lý ảo AI
    /// </summary>
    public class AIChatSessionModel
    {
        public Guid SessionGuid { get; set; }
        public int PortalId { get; set; }
        public int TotalMessages { get; set; }
        public DateTime StartedDate { get; set; }
        public DateTime LastActiveDate { get; set; }
        public List<AIChatMessageModel> Messages { get; set; } = new List<AIChatMessageModel>();
    }

    public class AIChatMessageModel
    {
        public long MessageId { get; set; }
        public Guid SessionGuid { get; set; }
        public string SenderType { get; set; } // USER, BOT, SYSTEM
        public string MessageText { get; set; }
        public string ReferencedDocsJson { get; set; }
        public List<AIKnowledgeItemModel> ReferencedDocs { get; set; } = new List<AIKnowledgeItemModel>();
        public int TokensUsed { get; set; }
        public int ProcessingMs { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// [E9-09] Request hỏi đáp gửi tới Chatbot Trợ lý ảo AI
    /// </summary>
    public class AIChatQueryRequest
    {
        public Guid? SessionGuid { get; set; }
        public string UserMessage { get; set; }
        public int PortalId { get; set; } = 0;
        public bool IsVoiceInput { get; set; } = false;
    }

    /// <summary>
    /// [E9-09] Response trả về từ Chatbot Trợ lý ảo AI
    /// </summary>
    public class AIChatQueryResponse
    {
        public bool Success { get; set; }
        public Guid SessionGuid { get; set; }
        public string BotReply { get; set; }
        public List<AIKnowledgeItemModel> Citations { get; set; } = new List<AIKnowledgeItemModel>();
        public List<string> SuggestedQuestions { get; set; } = new List<string>();
        public int ProcessingTimeMs { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Cấu hình Widget Chatbot nổi trên Portal (`BaseGovControlConfig`)
    /// </summary>
    public class AIChatbotWidgetConfigModel : GovSpecialized.BaseGovControlConfig
    {
        public string BotName { get; set; } = "Trợ Lý Ảo PortalT";
        public string WelcomeMessage { get; set; } = "Xin chào Quý công dân! Tôi là Trợ lý ảo AI của Portal Trung tâm. Tôi có thể hỗ trợ tra cứu Thủ tục hành chính, Văn bản quy phạm pháp luật, Bản đồ quy hoạch đô thị và Dự án đầu tư.";
        public string BotAvatarUrl { get; set; } = "/Contents/Base/imgs/ai-avatar.png";
        public bool EnableVoiceInput { get; set; } = true;
        public bool EnableTTSVoiceResponse { get; set; } = true;
        public string PrimaryColor { get; set; } = "#0284c7"; // Sky Blue
    }

    /// <summary>
    /// ViewModel cho Module Chatbot
    /// </summary>
    public class AIChatbotViewModel
    {
        public AIChatbotWidgetConfigModel Config { get; set; }
        public AIChatSessionModel Session { get; set; }
        public List<string> SampleQuestions { get; set; } = new List<string>
        {
            "Thủ tục cấp phép xây dựng nhà ở cần những giấy tờ gì?",
            "Thời hạn và lệ phí đăng ký thành lập doanh nghiệp?",
            "Bản đồ quy hoạch Khu đô thị mới Trung tâm có mật độ bao nhiêu?",
            "Công khai số liệu ngân sách nhà nước năm 2026?"
        };
    }
}
