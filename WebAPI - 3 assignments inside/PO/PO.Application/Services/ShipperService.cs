using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class ShipperService
{
    private readonly ICommonRepository<Shipper> _shipperRepository;

    public ShipperService(ICommonRepository<Shipper> shipperRepository)
    {
        _shipperRepository = shipperRepository;
    }

    public async Task<List<Shipper>> GetAllShipperAsync()
    {
        return await _shipperRepository.GetAllAsync();
    }

    public async Task<Shipper> GetShipperDetailsAsync(int ShipperId)
    {
        return await _shipperRepository.GetByIdAsync(ShipperId);
    }

    public async Task<int> RegisterShipper(Shipper item)
    {
        return await _shipperRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyShipper(Shipper item)
    {
        return await _shipperRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteShipper(int id)
    {
        return await _shipperRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Shipper>> GetPagedShipperAsync(
    PaginationParams parameters)
    {
        return await _shipperRepository.GetPagedAsync(parameters);
    }
}
