using Microsoft.EntityFrameworkCore;
public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Question>> GetByQuiz(int quizId)
    {
        return await _context.Questions
            .Where(q => q.QuizId == quizId)
            .ToListAsync();
    }

    public async Task<Question?> GetById(int id)
    {
        return await _context.Questions.FindAsync(id);
    }

    public async Task Add(Question question)
    {
        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Question question)
    {
        _context.Questions.Update(question);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Question question)
    {
        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();
    }
}