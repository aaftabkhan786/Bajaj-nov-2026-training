using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class OrderService
{
    private readonly ICommonRepository<Order> _orderRepository;

    public OrderService(ICommonRepository<Order> orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<Order>> GetAllOrderAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order> GetOrderDetailsAsync(int OrderId)
    {
        return await _orderRepository.GetByIdAsync(OrderId);
    }

    public async Task<int> RegisterOrder(Order item)
    {
        return await _orderRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyOrder(Order item)
    {
        return await _orderRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteOrder(int id)
    {
        return await _orderRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Order>> GetPagedOrderAsync(
    PaginationParams parameters)
    {
        return await _orderRepository.GetPagedAsync(parameters);
    }
}
