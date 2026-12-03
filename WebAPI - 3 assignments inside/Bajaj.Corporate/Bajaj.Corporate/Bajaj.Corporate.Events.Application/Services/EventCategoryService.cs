
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class EventCategoryService
{
    private readonly ICommonRepository<EventCategory> _eventCategoryRepository;

    public EventCategoryService(
        ICommonRepository<EventCategory> eventCategoryRepository)
    {
        _eventCategoryRepository = eventCategoryRepository;
    }

    public async Task<List<EventCategory>> GetAllEventCategoriesAsync()
    {
        return await _eventCategoryRepository.GetAllAsync();
    }

    public async Task<EventCategory?> GetEventCategoryByIdAsync(int id)
    {
        return await _eventCategoryRepository.GetByIdAsync(id);
    }

    public async Task<int> AddEventCategoryAsync(EventCategory eventCategory)
    {
        return await _eventCategoryRepository.AddAsync(eventCategory);
    }

    public async Task<int> UpdateEventCategoryAsync(EventCategory eventCategory)
    {
        return await _eventCategoryRepository.UpdateAsync(eventCategory);
    }

    public async Task<int> DeleteEventCategoryAsync(int id)
    {
        return await _eventCategoryRepository.DeleteAsync(id);
    }
}
