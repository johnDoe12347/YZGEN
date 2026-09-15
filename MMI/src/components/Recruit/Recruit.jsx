// import React, { useEffect } from "react";
// import Banner from "../Banner";
// import RecruitCard from "./RecruitCard";
// import { useNavigate } from "react-router-dom";
// import BottomBanner from "../../shared/BottomBanner";
// import { useVacancyData } from "../../store/useVacancyData";
// import { useTranslation } from "react-i18next";
// import Loading from "../Loading";
// import { getDriveImageUrl } from "../../constants/getDriveImageUrl";

// const Recruit = () => {
//   const navigate = useNavigate();
//   const { i18n } = useTranslation();
//   // 1. Grab the correct job data array and status states from your store
//   const latestJobList = useVacancyData((state) => state.latestJobList);
//   const isLoading = useVacancyData((state) => state.isLoading);
//   const error = useVacancyData((state) => state.error);
//   const { fetchVacancyData } = useVacancyData((state) => state.actions);
//   const bannerItem = useVacancyData((state) => state.bannerItem);
//   useEffect(() => {
//     fetchVacancyData(i18n.language);
//   }, [i18n.language, fetchVacancyData]);
//   if (isLoading) {
//     return <Loading />;
//   }
//   return (
//     <>
//       <Banner
//         text={bannerItem?.Title}
//         longtext={bannerItem?.Text}
//         img={
//           bannerItem?.Img
//             ? getDriveImageUrl(bannerItem.Img)
//             : "/ZappPartnerImg/serviceBannerBg.png"
//         }
//       />
//       <div className="bg-[url('/RecruitImg/recruitBg.svg')] bg-cover object-fill bg-top py-12 px-4 sm:px-6 lg:px-8 font-sans">
//         <div className="cusContainer text-left mx-auto text-3xl font-bold mb-6">
//           <p>
//             Latest{" "}
//             <span className="bg-gradient-to-r from-purple-400 to-purple-600 bg-clip-text text-transparent font-semibold">
//               jobs open
//             </span>
//           </p>
//         </div>

//         {/* 3. Handle Loading and Error Layout States */}
//         {isLoading && (
//           <div className="text-center py-12 text-gray-500 font-medium">
//             Loading opportunities...
//           </div>
//         )}

//         {error && (
//           <div className="text-center py-12 text-red-500 font-medium">
//             Error loading listings: {error}
//           </div>
//         )}

//         {/* 4. Pass parsed latest jobs down to the card renderer */}
//         {!isLoading && !error && (
//           <RecruitCard
//             jobOpenings={latestJobList}
//             onApplyClick={(job) => {
//               const targetReferenceCode = job.JobRef;
//               navigate("/application", {
//                 state: { jobRef: targetReferenceCode },
//               });
//             }}
//           />
//         )}
//       </div>

//       <BottomBanner
//         title="Ready to Modernize Your Business?"
//         text="Let us help you choose the right tools to drive your business forward.">
//         <button
//           className="py-3 px-10 bg-gradient-to-b from-[#d38de9] to-[#ab56c6] rounded-full text-white cursor-pointer"
//           onClick={() => navigate("/contactus")}>
//           Contact Sales
//         </button>
//       </BottomBanner>
//     </>
//   );
// };

// export default Recruit;

import React, { useEffect } from "react";
import Banner from "../Banner";
import RecruitCard from "./RecruitCard";
import { useNavigate } from "react-router-dom";
import BottomBanner from "../../shared/BottomBanner";
import { useVacancyData } from "../../store/useVacancyData";
import { useTranslation } from "react-i18next";
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import { Helmet } from "react-helmet-async"; // 1. Import Helmet

const Recruit = () => {
  const navigate = useNavigate();
  const { i18n } = useTranslation();

  // Grab job data and status states from store
  const latestJobList = useVacancyData((state) => state.latestJobList);
  const isLoading = useVacancyData((state) => state.isLoading);
  const error = useVacancyData((state) => state.error);
  const { fetchVacancyData } = useVacancyData((state) => state.actions);
  const bannerItem = useVacancyData((state) => state.bannerItem);

  useEffect(() => {
    fetchVacancyData(i18n.language);
  }, [i18n.language, fetchVacancyData]);

  if (isLoading) {
    return <Loading />;
  }

  // --- PREPARE DYNAMIC SEO VALUES ---
  const seoTitle = bannerItem?.Title
    ? `${bannerItem.Title} | MM Invest Careers`
    : "Careers & Recruitment | MM Invest";

  const seoDescription =
    bannerItem?.Text ||
    "Explore open job positions and career opportunities at MM Invest. Join our team today!";

  const bannerImgUrl = bannerItem?.Img
    ? getDriveImageUrl(bannerItem.Img)
    : `${window.location.origin}/ZappPartnerImg/serviceBannerBg.png`;

  const currentUrl = window.location.href;

  return (
    <>
      {/* 2. Inject Dynamic SEO Tags */}
      <Helmet>
        {/* Standard Metadata */}
        <title>{seoTitle}</title>
        <meta name="description" content={seoDescription} />
        <meta
          name="keywords"
          content="MM Invest Careers, Recruitment, Jobs, Hiring, Vacancies, Employment"
        />

        {/* Open Graph / Social Media Preview (LinkedIn, Facebook, Telegram) */}
        <meta property="og:type" content="website" />
        <meta property="og:title" content={seoTitle} />
        <meta property="og:description" content={seoDescription} />
        <meta property="og:image" content={bannerImgUrl} />
        <meta property="og:url" content={currentUrl} />

        {/* Twitter Card */}
        <meta name="twitter:card" content="summary_large_image" />
        <meta name="twitter:title" content={seoTitle} />
        <meta name="twitter:description" content={seoDescription} />
        <meta name="twitter:image" content={bannerImgUrl} />
      </Helmet>

      <Banner
        text={bannerItem?.Title}
        longtext={bannerItem?.Text}
        img={
          bannerItem?.Img
            ? getDriveImageUrl(bannerItem.Img)
            : "/ZappPartnerImg/serviceBannerBg.png"
        }
      />

      <div className="bg-[url('/RecruitImg/recruitBg.svg')] bg-cover object-fill bg-top py-12 px-4 sm:px-6 lg:px-8 font-sans">
        <div className="cusContainer text-left mx-auto text-3xl font-bold mb-6">
          <p>
            Latest{" "}
            <span className="bg-gradient-to-r from-purple-400 to-purple-600 bg-clip-text text-transparent font-semibold">
              jobs open
            </span>
          </p>
        </div>

        {/* Handle Loading and Error Layout States */}
        {isLoading && (
          <div className="text-center py-12 text-gray-500 font-medium">
            Loading opportunities...
          </div>
        )}

        {error && (
          <div className="text-center py-12 text-red-500 font-medium">
            Error loading listings: {error}
          </div>
        )}

        {/* Pass parsed latest jobs down to the card renderer */}
        {!isLoading && !error && (
          <RecruitCard
            jobOpenings={latestJobList}
            onApplyClick={(job) => {
              const targetReferenceCode = job.JobRef;
              navigate("/application", {
                state: { jobRef: targetReferenceCode },
              });
            }}
          />
        )}
      </div>

      <BottomBanner
        title="Ready to Modernize Your Business?"
        text="Let us help you choose the right tools to drive your business forward.">
        <button
          className="py-3 px-10 bg-gradient-to-b from-[#d38de9] to-[#ab56c6] rounded-full text-white cursor-pointer"
          onClick={() => navigate("/contact-us")}>
          Contact Sales
        </button>
      </BottomBanner>
    </>
  );
};

export default Recruit;
