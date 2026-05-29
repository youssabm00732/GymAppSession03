using GymSystem.BLL.VeiwModels.MemberVeiwModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IMemberServices
    {
        // Put All Services Here 
        // Get VeiwModels 
        // Post VeiwModels 

        #region GET services 
        // GET -> ana gyale model wna h7wlo l veiwModel 34an yro7 ll view 
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct); // For return all members 
        Task<MemberViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct = default); // For Get Member details 
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default); // For Get Health Record of Member (bel MemberId bta3o)
        Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default); // h update al veiw bta3 al member bdl al old data -> new  
        #endregion

        #region POST Services 
        // POST -> ana byb2a gyle VeiwModel -> b5lih model w yro7 fel Database 3nde yt5zn 
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default); // For Create Member  
        Task<bool> UpdateMemberDetailsAsync(int Id, MemberToUpdateViewModel model , CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int MemberId, CancellationToken ct = default);
        #endregion
    }
}
