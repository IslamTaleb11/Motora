using BusinessLayer.DTOs.Customers;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public class CustomerComplaintService
{
    private readonly CustomerComplaintRepository _repo;

    public CustomerComplaintService(CustomerComplaintRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> CreateAsync(CustomerComplaintCreateDTO dto)
    {
        if (dto == null) return 0;
        return await _repo.AddAsync(dto.Name.Trim(), dto.Description);
    }

    public async Task<CustomerComplaintDTO?> GetByIdAsync(int id)
    {
        var model = await _repo.GetByIdAsync(id);
        if (model == null) return null;
        return new CustomerComplaintDTO { Id = model.Id, Name = model.Name, Description = model.Description };
    }


    public async Task<(List<CustomerComplaintDTO> Items, int Total, int Active, int Inactive)> SearchAsync(BusinessLayer.DTOs.Customers.CustomerComplaintSearchDTO dto)
    {
        // dto.SearchTerm is required by DTO validation
        var (items, total, active, inactive) = await _repo.SearchPagedAsync(dto.SearchTerm, dto.Page, dto.PageSize);
        var dtos = items.Select(i => new CustomerComplaintDTO { Id = i.Id, Name = i.Name, Description = i.Description, IsActive = i.IsActive }).ToList();
        return (dtos, total, active, inactive);
    }

    public async Task<(int Total, int Active, int Inactive)> CountBreakdownAsync(BusinessLayer.DTOs.Customers.CustomerComplaintCountDTO dto)
    {
        return await _repo.CountBreakdownAsync(dto.SearchTerm);
    }

    public async Task<List<CustomerComplaintDTO>> GetPagedAsync(BusinessLayer.DTOs.Customers.CustomerComplaintListDTO dto)
    {
        var items = await _repo.GetPagedAsync(dto.Filter ?? Shared.Enums.CustomerFilterEnum.CustomerFilter.All, dto.Page, dto.PageSize);
        return items.Select(i => new CustomerComplaintDTO { Id = i.Id, Name = i.Name, Description = i.Description, IsActive = i.IsActive }).ToList();
    }

    public async Task<int> CountAsync(BusinessLayer.DTOs.Customers.CustomerComplaintCountDTO dto)
    {
        return await _repo.CountAsync(dto.SearchTerm, dto.Filter ?? Shared.Enums.CustomerFilterEnum.CustomerFilter.All);
    }

    public async Task<bool> UpdateAsync(int id, CustomerComplaintUpdateDTO dto)
    {
        if (dto == null) return false;
        return await _repo.UpdateAsync(id, dto.Name.Trim(), dto.Description);
    }

    public async Task<bool> InactivateAsync(int id)
    {
        return await _repo.SetActiveAsync(id, false);
    }

    public async Task<bool> ActivateAsync(int id)
    {
        return await _repo.SetActiveAsync(id, true);
    }
}
