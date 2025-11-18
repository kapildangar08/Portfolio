using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public interface IContactService
{
    ContactResponse ProcessContactRequest(ContactRequest request);
    IEnumerable<ContactSubmission> GetAllSubmissions();
    ContactSubmission? GetSubmissionById(int id);
    bool DeleteSubmission(int id);
    bool UpdateStatus(int id, string status);
}


