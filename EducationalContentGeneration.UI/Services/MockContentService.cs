using EducationalContentGeneration.UI.Models;

namespace EducationalContentGeneration.UI.Services;

public record MockContentService
{
    public Task<List<McqQuestion>> GenerateMcqAsync(ContentRequest req)
    {
        var pool = new List<McqQuestion>
        {
            new() { Question = $"Which of the following is a key indicator of a chemical reaction in {req.Topic}?", Options = ["Change in shape only", "Color change or gas evolution", "Change in texture", "Change in size"], Answer = "B", Explanation = "Chemical reactions are identified by observable changes such as color change, gas evolution, precipitate formation, or energy release." },
            new() { Question = $"What does a balanced chemical equation ensure?", Options = ["Equal volume on both sides", "Equal number of atoms for each element on both sides", "Equal mass of containers", "Same number of molecules"], Answer = "B", Explanation = "A balanced equation follows the law of conservation of mass — atoms are neither created nor destroyed." },
            new() { Question = "Which reaction involves a single compound breaking into simpler substances?", Options = ["Combination", "Displacement", "Decomposition", "Double displacement"], Answer = "C", Explanation = "Decomposition reactions break a single compound into two or more simpler substances." },
            new() { Question = "In a displacement reaction, which element replaces another?", Options = ["Less reactive replaces more reactive", "More reactive replaces less reactive", "Equal reactivity elements exchange", "No replacement occurs"], Answer = "B", Explanation = "A more reactive metal displaces a less reactive metal from its salt solution." },
            new() { Question = "What is an exothermic reaction?", Options = ["Absorbs heat from surroundings", "Releases heat to surroundings", "Occurs only at high temperatures", "Requires UV light to proceed"], Answer = "B", Explanation = "Exothermic reactions release energy as heat. Example: combustion of fuels." },
            new() { Question = "Which of the following best defines a catalyst?", Options = ["A substance consumed in the reaction", "A substance that slows the reaction", "A substance that speeds up a reaction without being consumed", "A product of the reaction"], Answer = "C", Explanation = "Catalysts lower activation energy, increasing reaction rate without being permanently changed." },
            new() { Question = "What is the role of activation energy in a chemical reaction?", Options = ["Energy released during reaction", "Minimum energy needed to start the reaction", "Energy stored in products", "Total energy of reactants"], Answer = "B", Explanation = "Activation energy is the minimum energy required for reactant molecules to collide and form products." },
            new() { Question = "Which gas is produced when zinc reacts with dilute hydrochloric acid?", Options = ["Oxygen", "Carbon dioxide", "Hydrogen", "Nitrogen"], Answer = "C", Explanation = "Zn + 2HCl → ZnCl₂ + H₂↑. Hydrogen gas is evolved, confirmed by the pop test." },
        };
        return Task.FromResult(pool.Take(Math.Min(req.NoOfQuestions, pool.Count)).ToList());
    }

    public Task<List<ShortAnswerQuestion>> GenerateShortAnswerAsync(ContentRequest req)
    {
        var pool = new List<ShortAnswerQuestion>
        {
            new() { Question = $"What is {req.Topic}? Define it with an example.", Answer = $"{req.Topic} refers to a fundamental concept in {req.Subject} that describes specific interactions or transformations. For example, in everyday life we observe this when cooking food or burning fuel.", KeyPoints = ["Definition", "Example", $"Relevance to {req.Subject}"] },
            new() { Question = "State the law of conservation of mass.", Answer = "The law of conservation of mass states that matter cannot be created or destroyed in a chemical reaction. The total mass of reactants equals the total mass of products.", KeyPoints = ["Mass conserved", "Reactants = Products", "Balanced equations"] },
            new() { Question = "Differentiate between physical and chemical changes with examples.", Answer = "Physical changes alter form without changing chemical composition (e.g., melting ice). Chemical changes produce new substances with different properties (e.g., burning wood).", KeyPoints = ["Physical: reversible", "Chemical: new substance", "Examples given"] },
            new() { Question = "What factors affect the rate of a chemical reaction?", Answer = "Rate is affected by: (1) Temperature — higher temp increases rate, (2) Concentration — more concentrated solutions react faster, (3) Catalyst — lowers activation energy, (4) Surface area — finely divided substances react faster.", KeyPoints = ["Temperature", "Concentration", "Catalyst", "Surface area"] },
            new() { Question = "Explain the difference between endothermic and exothermic reactions.", Answer = "Exothermic reactions release energy to surroundings — e.g., combustion. Endothermic reactions absorb energy from surroundings — e.g., photosynthesis.", KeyPoints = ["Exothermic: releases heat", "Endothermic: absorbs heat", "Real-world examples"] },
        };
        return Task.FromResult(pool.Take(Math.Min(req.NoOfQuestions, pool.Count)).ToList());
    }

    public Task<List<LongAnswerQuestion>> GenerateLongAnswerAsync(ContentRequest req)
    {
        var pool = new List<LongAnswerQuestion>
        {
            new() { Question = $"Describe in detail the types of chemical reactions with examples for each type. ({req.ClassLevel} level)", Answer = "Chemical reactions are classified into five major types:\n\n1. Combination Reaction: Two or more substances combine to form a single product.\nExample: 2H₂ + O₂ → 2H₂O\n\n2. Decomposition Reaction: A single compound breaks into simpler substances.\nExample: 2H₂O → 2H₂ + O₂\n\n3. Displacement Reaction: A more reactive element displaces a less reactive one.\nExample: Zn + CuSO₄ → ZnSO₄ + Cu\n\n4. Double Displacement: Exchange of ions between two compounds.\nExample: NaCl + AgNO₃ → AgCl↓ + NaNO₃\n\n5. Redox Reaction: Simultaneous oxidation and reduction.\nExample: CuO + H₂ → Cu + H₂O", Example = "Rusting of iron is a combination + redox reaction: 4Fe + 3O₂ + xH₂O → 2Fe₂O₃·xH₂O", Explanation = "Understanding reaction types helps predict products, balance equations, and apply chemistry to industrial and biological processes." },
            new() { Question = "Explain oxidation and reduction with balanced equations and real-world applications.", Answer = "Oxidation and Reduction (Redox) reactions always occur together:\n\nOxidation: Loss of electrons or gain of oxygen. The substance oxidized is the reducing agent.\n\nReduction: Gain of electrons or loss of oxygen. The substance reduced is the oxidizing agent.\n\nExample: CuO + H₂ → Cu + H₂O\n- CuO is reduced (loses oxygen) → oxidizing agent\n- H₂ is oxidized (gains oxygen) → reducing agent", Example = "Electroplating uses redox reactions: a thin layer of metal is deposited on an object using electrolysis.", Explanation = "Redox reactions are fundamental to metabolism, corrosion, batteries, and industrial processes like smelting." },
        };
        return Task.FromResult(pool.Take(Math.Min(req.NoOfQuestions, pool.Count)).ToList());
    }

    public Task<EvaluatorResult> EvaluateAnswerAsync(EvaluatorRequest req)
    {
        var keywords = new[] { "electron", "proton", "neutron", "nucleus", "atom", "ion", "molecule", "reaction", "element", "compound" };
        var isCorrect = keywords.Any(k => req.Answer.ToLower().Contains(k));
        return Task.FromResult(new EvaluatorResult
        {
            IsCorrect = isCorrect,
            Explanation = isCorrect
                ? $"Correct! \"{req.Answer}\" demonstrates understanding of the concept. In {req.Subject}, this is a foundational topic relating to the structure and behavior of matter."
                : $"Not quite. The answer \"{req.Answer}\" needs revision. For the question \"{req.Question}\", consider revisiting the relevant chapter in {req.Subject}."
        });
    }

    public async Task<QuestionPaperResult> GenerateQuestionPaperAsync(QuestionPaperRequest req)
    {
        var baseReq = new ContentRequest { Subject = req.Subject, Topic = req.Subject, ClassLevel = req.ClassLevel, DifficultyLevel = req.DifficultyLevel };
        var mcqs = await GenerateMcqAsync(baseReq with { NoOfQuestions = req.McqCount });
        var sas  = await GenerateShortAnswerAsync(baseReq with { NoOfQuestions = req.ShortAnswerCount });
        var las  = await GenerateLongAnswerAsync(baseReq with { NoOfQuestions = req.LongAnswerCount });
        return new QuestionPaperResult { McqSection = mcqs, ShortAnswerSection = sas, LongAnswerSection = las, TotalMarks = req.TotalMarks, Duration = req.ExamDuration };
    }

    public Task<string> SendPromptAsync(string prompt)
    {
        var lower = prompt.ToLower();
        var response = lower switch
        {
            var p when p.Contains("faq") => "Here are some FAQs on the requested topic:\n\nQ1: What is a chemical reaction?\nA: A process where reactants are converted to products with new properties.\n\nQ2: What is a balanced equation?\nA: One where atoms of each element are equal on both sides.\n\nQ3: What are the types of chemical reactions?\nA: Combination, decomposition, displacement, double displacement, and redox.",
            var p when p.Contains("mcq") => "I can generate MCQs for you! For best results use the MCQ Generator in the sidebar — it gives you full control over subject, topic, grade and difficulty.",
            var p when p.Contains("short") => "Sure! I can generate short answer questions. Use the Short Answer page for structured output, or describe exactly what you need here.",
            var p when p.Contains("question paper") || p.Contains("exam") => "For a full question paper with MCQ + Short Answer + Long Answer sections, head to the Question Paper Builder in the sidebar!",
            _ => $"Got it! Processing: \"{prompt}\"\n\nI can help generate MCQs, short answers, long answers, FAQs, and evaluate student responses. Try being specific — e.g. \"Generate 5 MCQs on photosynthesis for Class 9, Medium difficulty\"."
        };
        return Task.FromResult(response);
    }
}
