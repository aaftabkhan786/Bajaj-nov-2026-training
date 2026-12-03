using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class OrderDetailService
{
    private readonly ICommonRepository<OrderDetail> _orderDetailRepository;

    public OrderDetailService(ICommonRepository<OrderDetail> OrderDetailRepository)
    {
        _orderDetailRepository = OrderDetailRepository;
    }

    public async Task<List<OrderDetail>> GetAllOrderDetailAsync()
    {
        return await _orderDetailRepository.GetAllAsync();
    }

    public async Task<OrderDetail> GetOrderDetailDetailsAsync(int OrderDetailId)
    {
        return await _orderDetailRepository.GetByIdAsync(OrderDetailId);
    }

    public async Task<int> RegisterOrderDetail(OrderDetail item)
    {
        return await _orderDetailRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyOrderDetail(OrderDetail item)
    {
        return await _orderDetailRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteOrderDetail(int id)
    {
        return await _orderDetailRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<OrderDetail>> GetPagedOrderDetailAsync(
    PaginationParams parameters)
    {
        return await _orderDetailRepository.GetPagedAsync(parameters);
    }
}
