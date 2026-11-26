using Domain.Dtos.Tenant;
using Domain.Entities.PropertyMgt;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Tenant
{
    public interface ITenantService
    {
        Task CreateTenantAsync(IFormFile passportphoto, IFormFile idfront, IFormFile idback, TenantDto tenantDto);
        Task UpdateTenantAsync(IFormFile? passportphoto, IFormFile? idfront, IFormFile? idback, TenantDto tenant, int tenantid);
        Task DeleteTenantAsync(int id);
        Task DeleteTenantAndAllDataAsync(int id);
        Task<PropertyTenant> GetTenantByIdAsync(int id);
        Task<IEnumerable<PropertyTenant>> GetAllTenantsAsync();
        Task<IEnumerable<PropertyTenant>> GetTenantsByPropertyIdAsync(int propertyId);
        Task<IEnumerable<PropertyTenant>> GetTenantsByCaretakerIdAsync(int caretakerId);
        Task<IEnumerable<PropertyTenant>> GetTenantsByCaretakerIdAndPropertyIdAsync(int caretakerId, int propertyId);
        Task UpdateTenantInvoiceDayAsync(int tenantId, int? invoiceGenerationDay);
        Task UpdateTenantNextInvoiceDateAsync(int tenantId, DateTime? nextInvoiceDate);
    }
}
