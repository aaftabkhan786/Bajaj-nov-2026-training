
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventService
{
    private readonly ICommonRepository<Event> _eventRepository;

    public EventService(ICommonRepository<Event> eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        return await _eventRepository.GetAllAsync();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        return await _eventRepository.GetByIdAsync(id);
    }

    public async Task<int> AddEventAsync(Event corporateEvent)
    {
        return await _eventRepository.AddAsync(corporateEvent);
    }

    public async Task<int> UpdateEventAsync(Event corporateEvent)
    {
        return await _eventRepository.UpdateAsync(corporateEvent);
    }

    public async Task<int> DeleteEventAsync(int id)
    {
        return await _eventRepository.DeleteAsync(id);
    }
}
