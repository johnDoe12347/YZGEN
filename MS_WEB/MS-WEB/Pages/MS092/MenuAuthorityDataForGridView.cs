using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS092
{
    public class MenuAuthorityDataForGridView
    {
        public MenuAuthorityDataForGridView() { }

        public MenuAuthorityDataForGridView(MsmMenuAuth msmMenuAuthority, List<MsmCommon> menuAuthorityCommonList,
            List<MsmCommon> specifyKindCommonList, List<MsmCommon> useCdCommonList)
        {
            SpecifyKind = msmMenuAuthority.SpecifyKind;
            SpecifyKindNm = specifyKindCommonList.FindValueOneByCommonCd(SpecifyKind.ToString());
            UseCd = msmMenuAuthority.UseCd;
            UseNm = SpecifyKind == 1 ? useCdCommonList.FindValueOneByCommonCd(UseCd) : UseCd;
            MenuCd = msmMenuAuthority.MenuCd;
            MenuNm = menuAuthorityCommonList.FindValueOneByCommonCd(MenuCd);
            UpdateDt = msmMenuAuthority.UpdateDt;
            DeleteFlg = msmMenuAuthority.DeleteFlg;
        }

        public string AlreadyRegistered { get; set; }
        public int SpecifyKind { get; set; }
        public string? SpecifyKindNm { get; set; }
        public string UseCd { get; set; }
        public string? UseNm { get; set; }
        public string MenuCd { get; set; }
        public string? MenuNm { get; set; }
        public string FunctionGroup { get; set; }
        public DateTime? UpdateDt { get; set; }
        public int? DeleteFlg { get; set; } = 0;

        public MsmMenuAuth ConvertToMsmMenuAuth()
        {
            return new MsmMenuAuth
            {
                SpecifyKind = this.SpecifyKind,
                UseCd = this.UseCd,
                MenuCd = this.MenuCd,
                UpdateDt = this.UpdateDt,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
