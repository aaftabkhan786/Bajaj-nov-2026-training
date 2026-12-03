
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventRegistrationService
{
    private readonly ICommonRepository<EventRegistration> _eventRegistrationRepository;

    public EventRegistrationService(
        ICommonRepository<EventRegistration> eventRegistrationRepository)
    {
        _eventRegistrationRepository = eventRegistrationRepository;
    }

    public async Task<List<EventRegistration>> GetAllEventRegistrationsAsync()
    {
        return await _eventRegistrationRepository.GetAllAsync();
    }

    public async Task<EventRegistration?> GetEventRegistrationByIdAsync(int id)
    {
        return await _eventRegistrationRepository.GetByIdAsync(id);
    }

    public async Task<int> AddEventRegistrationAsync(EventRegistration registration)
    {
        return await _eventRegistrationRepository.AddAsync(registration);
    }

    public async Task<int> UpdateEventRegistrationAsync(EventRegistration registration)
    {
        return await _eventRegistrationRepository.UpdateAsync(registration);
    }

    public async Task<int> DeleteEventRegistrationAsync(int id)
    {
        return await _eventRegistrationRepository.DeleteAsync(id);
    }
}
