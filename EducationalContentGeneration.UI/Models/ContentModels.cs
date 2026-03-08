namespace EducationalContentGeneration.UI.Models;

public enum ContentType { Mcq, ShortAnswer, LongAnswer, Evaluator, QuestionPaper }
public enum DifficultyLevel { Easy, Medium, Hard }

public record ContentRequest
{
    public ContentType ContentType { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string ClassLevel { get; set; } = string.Empty;
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;
    public int NoOfQuestions { get; set; } = 8;
}

public class EvaluatorRequest
{
    public ContentType ContentType { get; set; } = ContentType.Evaluator;
    public string Subject { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

public class QuestionPaperRequest
{
    public ContentType ContentType { get; set; } = ContentType.QuestionPaper;
    public string Subject { get; set; } = string.Empty;
    public string ClassLevel { get; set; } = string.Empty;
    public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;
    public int McqCount { get; set; } = 10;
    public int ShortAnswerCount { get; set; } = 5;
    public int LongAnswerCount { get; set; } = 3;
    public string ExamDuration { get; set; } = "60 min";
    public int TotalMarks { get; set; } = 40;
    public bool ExamMode { get; set; } = true; // true = hide answers, false = show answers
}

public class PromptRequest { public string Prompt { get; set; } = string.Empty; }

// Response models matching backend plugin output formats
public class McqQuestion
{
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public string Answer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
}

public class ShortAnswerQuestion
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public List<string> KeyPoints { get; set; } = new();
}

public class LongAnswerQuestion
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
}

public class EvaluatorResult
{
    public bool IsCorrect { get; set; }
    public string Explanation { get; set; } = string.Empty;
}

public class QuestionPaperResult
{
    public List<McqQuestion> McqSection { get; set; } = new();
    public List<ShortAnswerQuestion> ShortAnswerSection { get; set; } = new();
    public List<LongAnswerQuestion> LongAnswerSection { get; set; } = new();
    public int TotalMarks { get; set; }
    public string Duration { get; set; } = string.Empty;
}

public class ChatMessage
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
    public bool IsLoading { get; set; } = false;
}
