using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class PartnetRepository : BaseRepository<PartnerEntity>, IPartnerRepository
    {
        public PartnetRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<PageResult<PartnerDto>> GetPagePartnersAsync(PartnerListQuery query)
        {
            var dbContext = _context;
            {
                int count = 0;
                IEnumerable<PartnerDto> data = null;
                if (string.IsNullOrEmpty(query.Name))
                {
            
                    data = await dbContext.PartnersView.OrderBy(item => item.CreateTime).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                    count = data.Count();
                }
                else
                {
                      data   = await dbContext.PartnersView.Where(item => item.Name.Contains(query.Name)).OrderBy(item => item.CreateTime).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                    count = data.Count();
                }
                var rst = new PageResult<PartnerDto>();
                rst.Data = data;
                rst.DataTotal = count;
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
        }
    }
}