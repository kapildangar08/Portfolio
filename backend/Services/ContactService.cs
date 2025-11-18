using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public class ContactService : IContactService
{
    private readonly List<ContactSubmission> _submissions = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public ContactResponse ProcessContactRequest(ContactRequest request)
    {
        lock (_lock)
        {
            var submission = new ContactSubmission(
                Id: _nextId++,
                Name: request.Name,
                Email: request.Email,
                Message: request.Message,
                Phone: request.Phone,
                SubmittedAt: DateTime.UtcNow,
                Status: "Pending"
            );

            _submissions.Add(submission);
        }

        // TODO: Add email sending logic, database storage, etc.
        
        return new ContactResponse("✨ Your message has been received! I appreciate you taking the time to reach out. I'll review your message and get back to you as soon as possible. Looking forward to connecting with you! 🚀");
    }

    public IEnumerable<ContactSubmission> GetAllSubmissions()
    {
        lock (_lock)
        {
            return _submissions.OrderBy(s => s.Id).ToList();
        }
    }

    public ContactSubmission? GetSubmissionById(int id)
    {
        lock (_lock)
        {
            return _submissions.FirstOrDefault(s => s.Id == id);
        }
    }

    public bool DeleteSubmission(int id)
    {
        lock (_lock)
        {
            var submission = _submissions.FirstOrDefault(s => s.Id == id);
            if (submission != null)
            {
                _submissions.Remove(submission);
                return true;
            }
            return false;
        }
    }

    public bool UpdateStatus(int id, string status)
    {
        lock (_lock)
        {
            var submission = _submissions.FirstOrDefault(s => s.Id == id);
            if (submission != null)
            {
                var index = _submissions.IndexOf(submission);
                var updated = submission with { Status = status };
                _submissions[index] = updated;
                return true;
            }
            return false;
        }
    }
}


