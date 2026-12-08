using MS_WEB.Data;

namespace MS_WEB.Pages.MS078
{
    public class ImdgUnDataForView
    {
        public ImdgUnDataForView() { }

        public ImdgUnDataForView(MsmImdgUn imdgUn) 
        {
            ImdgUnDiv = imdgUn.ImdgUnDiv;
            ImdgUnCd = imdgUn.ImdgUnCd;
            ImdgUnNm = imdgUn.ImdgUnNm;
        }

        public int ImdgUnDiv { get; set; }
        public string ImdgUnCd { get; set; } = null!;
        public string ImdgUnNm { get; set; }

        public ImdgUnDataForView Clone()
        {
            return new ImdgUnDataForView
            {
                ImdgUnDiv = this.ImdgUnDiv,
                ImdgUnCd = this.ImdgUnCd,
                ImdgUnNm = this.ImdgUnNm
            };
        }

        public MsmImdgUn ConvertToMsmImdgUn(string userName)
        {
            return new MsmImdgUn
            {
                ImdgUnDiv = this.ImdgUnDiv,
                ImdgUnCd = this.ImdgUnCd,
                ImdgUnNm = this.ImdgUnNm,
                LastUpdatedByCd = userName
            };
        }
    }
}
