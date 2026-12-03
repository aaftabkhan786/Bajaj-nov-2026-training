
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventSessionService
{
    private readonly ICommonRepository<EventSession> _eventSessionRepository;

    public EventSessionService(
        ICommonRepository<EventSession> eventSessionRepository)
    {
        _eventSessionRepository = eventSessionRepository;
    }

    public async Task<List<EventSession>> GetAllEventSessionsAsync()
    {
        return await _eventSessionRepository.GetAllAsync();
    }

    public async Task<EventSession?> GetEventSessionByIdAsync(int id)
    {
        return await _eventSessionRepository.GetByIdAsync(id);
    }

    public async Task<int> AddEventSessionAsync(EventSession eventSession)
    {
        return await _eventSessionRepository.AddAsync(eventSession);
    }

    public async Task<int> UpdateEventSessionAsync(EventSession eventSession)
    {
        return await _eventSessionRepository.UpdateAsync(eventSession);
    }

    public async Task<int> DeleteEventSessionAsync(int id)
    {
        return await _eventSessionRepository.DeleteAsync(id);
    }
}
