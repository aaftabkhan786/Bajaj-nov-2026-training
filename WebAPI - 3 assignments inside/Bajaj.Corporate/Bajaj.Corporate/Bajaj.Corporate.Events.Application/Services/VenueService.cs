
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class VenueService
{
    private readonly ICommonRepository<Venue> _venueRepository;

    public VenueService(ICommonRepository<Venue> venueRepository)
    {
        _venueRepository = venueRepository;
    }

    public async Task<List<Venue>> GetAllVenuesAsync()
    {
        return await _venueRepository.GetAllAsync();
    }

    public async Task<Venue?> GetVenueByIdAsync(int id)
    {
        return await _venueRepository.GetByIdAsync(id);
    }

    public async Task<int> AddVenueAsync(Venue venue)
    {
        return await _venueRepository.AddAsync(venue);
    }

    public async Task<int> UpdateVenueAsync(Venue venue)
    {
        return await _venueRepository.UpdateAsync(venue);
    }

    public async Task<int> DeleteVenueAsync(int id)
    {
        return await _venueRepository.DeleteAsync(id);
    }
}

