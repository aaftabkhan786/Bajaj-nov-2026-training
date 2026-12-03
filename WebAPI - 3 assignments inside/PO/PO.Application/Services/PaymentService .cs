using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class PaymentService
{
    private readonly ICommonRepository<Payment> _paymentRepository;

    public PaymentService(ICommonRepository<Payment> paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<List<Payment>> GetAllPaymentAsync()
    {
        return await _paymentRepository.GetAllAsync();
    }

    public async Task<Payment> GetPaymentDetailsAsync(int PaymentId)
    {
        return await _paymentRepository.GetByIdAsync(PaymentId);
    }

    public async Task<int> RegisterPayment(Payment item)
    {
        return await _paymentRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyPayment(Payment item)
    {
        return await _paymentRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeletePayment(int id)
    {
        return await _paymentRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Payment>> GetPagedPaymentAsync(
    PaginationParams parameters)
    {
        return await _paymentRepository.GetPagedAsync(parameters);
    }
}
