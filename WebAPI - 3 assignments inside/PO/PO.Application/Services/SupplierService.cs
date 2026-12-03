using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class SupplierService
{
    private readonly ICommonRepository<Supplier> _SupplierRepository;

    public SupplierService(ICommonRepository<Supplier> SupplierRepository)
    {
        _SupplierRepository = SupplierRepository;
    }

    public async Task<List<Supplier>> GetAllSupplierAsync()
    {
        return await _SupplierRepository.GetAllAsync();
    }

    public async Task<Supplier> GetSupplierDetailsAsync(int SupplierId)
    {
        return await _SupplierRepository.GetByIdAsync(SupplierId);
    }

    public async Task<int> RegisterSupplier(Supplier item)
    {
        return await _SupplierRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifySupplier(Supplier item)
    {
        return await _SupplierRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteSupplier(int id)
    {
        return await _SupplierRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Supplier>> GetPagedSupplierAsync(
    PaginationParams parameters)
    {
        return await _SupplierRepository.GetPagedAsync(parameters);
    }
}
