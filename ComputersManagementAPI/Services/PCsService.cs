using ComputersManagementAPI.Data;
using ComputersManagementAPI.DTOs;
using ComputersManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputersManagementAPI.Services;

public class PCsService : IPCsService
{
        private readonly AppDbContext _context;

        public PCsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PCResponseDto>> GetAllAsync()
        {
            return await _context.PCs
                .Select(pc => new PCResponseDto
                {
                    Id = pc.Id,
                    Name = pc.Name,
                    Weight = pc.Weight,
                    Warranty = pc.Warranty,
                    CreatedAt = pc.CreatedAt,
                    Stock = pc.Stock
                })
                .ToListAsync();
        }

        public async Task<PCDetailsResponseDto?> GetDetailsByIdAsync(int id)
        {
            return await _context.PCs
                .Where(pc => pc.Id == id)
                .Select(pc => new PCDetailsResponseDto
                {
                    Id = pc.Id,
                    Name = pc.Name,
                    Weight = pc.Weight,
                    Warranty = pc.Warranty,
                    CreatedAt = pc.CreatedAt,
                    Stock = pc.Stock,
                    Components = pc.PCComponents.Select(pcc => new PCComponentDto
                    {
                        Amount = pcc.Amount,
                        Component = new ComponentDto
                        {
                            Code = pcc.Component.Code.Trim(),
                            Name = pcc.Component.Name,
                            Description = pcc.Component.Description,
                            Manufacturer = new ManufacturerDto
                            {
                                Id = pcc.Component.ComponentManufacturer.Id,
                                Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                                FullName = pcc.Component.ComponentManufacturer.FullName,
                                FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate.ToString("yyyy-MM-dd")
                            },
                            Type = new TypeDto
                            {
                                Id = pcc.Component.ComponentType.Id,
                                Abbreviation = pcc.Component.ComponentType.Abbreviation,
                                Name = pcc.Component.ComponentType.Name
                            }
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PCResponseDto> CreateAsync(CreatePCRequestDto request)
        {
            var newPc = new PC
            {
                Name = request.Name,
                Weight = request.Weight,
                Warranty = request.Warranty,
                CreatedAt = request.CreatedAt,
                Stock = request.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            return new PCResponseDto
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdatePCRequestDto request)
        {
            var existingPc = await _context.PCs.FirstOrDefaultAsync(pc => pc.Id == id);
            if (existingPc == null) return false;

            existingPc.Name = request.Name;
            existingPc.Weight = request.Weight;
            existingPc.Warranty = request.Warranty;
            existingPc.CreatedAt = request.CreatedAt;
            existingPc.Stock = request.Stock;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pcToDelete = await _context.PCs.FirstOrDefaultAsync(pc => pc.Id == id);
            if (pcToDelete == null) return false;

            _context.PCs.Remove(pcToDelete);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return await _context.PCs.AnyAsync(pc => pc.Name == name && pc.Id != excludeId.Value);
            }
            return await _context.PCs.AnyAsync(pc => pc.Name == name);
        }
    }