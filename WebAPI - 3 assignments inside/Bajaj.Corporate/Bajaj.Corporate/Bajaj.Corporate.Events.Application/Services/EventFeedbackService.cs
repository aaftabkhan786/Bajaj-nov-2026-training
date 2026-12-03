
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventFeedbackService
{
    private readonly ICommonRepository<EventFeedback> _eventFeedbackRepository;

    public EventFeedbackService(
        ICommonRepository<EventFeedback> eventFeedbackRepository)
    {
        _eventFeedbackRepository = eventFeedbackRepository;
    }

    public async Task<List<EventFeedback>> GetAllEventFeedbacksAsync()
    {
        return await _eventFeedbackRepository.GetAllAsync();
    }

    public async Task<EventFeedback?> GetEventFeedbackByIdAsync(int id)
    {
        return await _eventFeedbackRepository.GetByIdAsync(id);
    }

    public async Task<int> AddEventFeedbackAsync(EventFeedback feedback)
    {
        return await _eventFeedbackRepository.AddAsync(feedback);
    }

    public async Task<int> UpdateEventFeedbackAsync(EventFeedback feedback)
    {
        return await _eventFeedbackRepository.UpdateAsync(feedback);
    }

    public async Task<int> DeleteEventFeedbackAsync(int id)
    {
        return await _eventFeedbackRepository.DeleteAsync(id);
    }
}
