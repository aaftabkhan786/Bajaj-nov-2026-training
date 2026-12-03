using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class InvoiceService
{
    private readonly ICommonRepository<Invoice> _invoiceRepository;

    public InvoiceService(ICommonRepository<Invoice> invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<List<Invoice>> GetAllInvoiceAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice> GetInvoiceDetailsAsync(int InvoiceId)
    {
        return await _invoiceRepository.GetByIdAsync(InvoiceId);
    }

    public async Task<int> RegisterInvoice(Invoice item)
    {
        return await _invoiceRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyInvoice(Invoice item)
    {
        return await _invoiceRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteInvoice(int id)
    {
        return await _invoiceRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Invoice>> GetPagedInvoiceAsync(
    PaginationParams parameters)
    {
        return await _invoiceRepository.GetPagedAsync(parameters);
    }
}
