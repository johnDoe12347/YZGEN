// import React, { useState } from "react";
// import TemplateNo31 from "../Components/HomePage/TemplateNo31";
// import ClientRelationshipSection from "../Components/HomePage/ClientRelationshipSection";
// import { FaCaretRight } from "react-icons/fa6";
// import { useLocation, useNavigate, Navigate } from "react-router-dom";
// import ImageCard from "../Components/shares/ImageCard";

// const AccountService = () => {
//   const location = useLocation();
//   const [serviceData] = useState(() => {
//     const routeStateData = location.state?.serviceData;

//     if (routeStateData) {
//       try {
//         localStorage.setItem(
//           "accountServiceData",
//           JSON.stringify(routeStateData),
//         );
//       } catch (e) {
//         console.error("Could not save serviceData to localStorage", e);
//       }
//       return routeStateData;
//     }

//     try {
//       const savedData = localStorage.getItem("accountServiceData");
//       return savedData ? JSON.parse(savedData) : null;
//     } catch (e) {
//       console.error("Could not parse serviceData from localStorage", e);
//       return null;
//     }
//   });

//   // Redirect to home if accessed directly without any saved data
//   if (!serviceData) {
//     return <Navigate to="/home" replace />;
//   }

//   // console.log(location.state);
//   // console.log(serviceData, "Account service data");
//   const bannerTitle = serviceData?.banners?.[0]?.name;
//   const bannerImg = serviceData?.banners?.[0]?.image_desktop_url;
//   const bannerContent =
//     serviceData?.banners?.[0]?.content ||
//     serviceData?.banners?.[0]?.short_description;
//   const categoryName = serviceData?.category?.name;
//   const categoryDescription = serviceData?.category?.short_description;
//   const dynamicItems = (serviceData?.posts || []).map((post, i) => {
//     const imageIndex = (i % 6) + 1;
//     return {
//       id: post.id,
//       img:
//         post.featured_desktop_image ||
//         post.featured_mobile_image ||
//         `/ASImg/ASImg${imageIndex}.png`,
//       title: post.title,
//       text: post.content || post.short_description || "",
//       readMore: "Read More",
//       icon: <FaCaretRight />,
//       slug: post.slug,
//     };
//   });
//   const banner2Title = serviceData?.banners?.[1]?.name;
//   const banner2Content =
//     serviceData?.banners?.[1]?.content ||
//     serviceData?.banners?.[1]?.short_description;
//   const banner2Img = serviceData?.banners?.[1]?.image_desktop_url;
//   const banner3Title = serviceData?.banners?.[2]?.name;
//   const banner3Content = serviceData?.banners?.[2]?.content;
//   const banner3ShortDescription = serviceData?.banners?.[2]?.short_description;
//   const banner3Img = serviceData?.banners?.[2]?.image_desktop_url;
//   const banner4Title = serviceData?.banners?.[3]?.name;
//   const banner4Content = serviceData?.banners?.[3]?.content;
//   const banner4ShortDescription = serviceData?.banners?.[3]?.short_description;
//   const banner4Img = serviceData?.banners?.[3]?.image_desktop_url;
//   return (
//     <>
//       <div className="flex lg:flex-nowrap flex-wrap cusContainer mx-auto justify-center lg:justify-between gap-10 items-center">
//         <div className="lg:pr-20 pr-0 px-10 pt-10 lg:pt-0 ">
//           <p
//             className="text-3xl text-gray-900 font-bold"
//             dangerouslySetInnerHTML={{ __html: bannerTitle }}
//           />

//           <p
//             className="pt-4 text-gray-600 text-justify"
//             dangerouslySetInnerHTML={{ __html: bannerContent }}
//           />
//         </div>
//         <div className="lg:pt-10">
//           <ImageCard Img={bannerImg || "accountServiceImg.png"} />
//         </div>
//       </div>
//       {/* second section  */}
//       <TemplateNo31
//         text={categoryDescription}
//         title={categoryName}
//         items={dynamicItems}
//       />
//       {/* Third section */}
//       <ClientRelationshipSection
//         img={banner2Img}
//         title={banner2Title}
//         description={banner2Content}
//       />
//       {/* REd section */}
//       <div className="w-full min-h-[500px] flex flex-col lg:flex-row  text-white">
//         {/* LEFT PANEL: Dark Gray "Ready to Get Started?" */}
//         <div className="w-full lg:w-[35%] bg-[#3A3B3C] p-8 md:p-12 xl:p-16 flex flex-col justify-between">
//           <div className="space-y-4 max-w-sm">
//             <span
//               className="text-[#E5A93B] text-[10px] md:text-xs font-bold tracking-widest uppercase block"
//               dangerouslySetInnerHTML={{
//                 __html: banner3Title || "Ready to Get Started?",
//               }}
//             />
//             <h2
//               className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
//               dangerouslySetInnerHTML={{
//                 __html:
//                   banner3ShortDescription ||
//                   "Open an account with us and experience the convenience of modern banking.",
//               }}
//             />
//             <p
//               className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed"
//               dangerouslySetInnerHTML={{
//                 __html: banner3Content || "Open an Account Today.",
//               }}
//             />
//           </div>

//           <div className="mt-8 lg:mt-0">
//             <button className="bg-[#8A061A] hover:bg-[#6F0413] transition-colors text-white font-bold text-xs md:text-sm py-3 px-8 rounded-xs tracking-wider uppercase shadow-md">
//               Apply Now
//             </button>
//           </div>
//         </div>

//         {/* RIGHT PANEL: Deep Crimson "Customer Service and Support" */}
//         <div className="w-full lg:w-[65%] bg-[#6B0311] p-8 md:p-12 xl:p-16 flex flex-col md:flex-row justify-between gap-12">
//           {/* Support Call-to-action text column */}
//           <div className="w-full md:w-[45%] flex flex-col justify-between">
//             <div className="space-y-4">
//               <span
//                 className="text-gray-300 text-[10px] md:text-xs font-semibold tracking-widest uppercase block"
//                 dangerouslySetInnerHTML={{
//                   __html: banner4Title || "Customer Support",
//                 }}></span>
//               <h2
//                 className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
//                 dangerouslySetInnerHTML={{
//                   __html:
//                     banner4ShortDescription || "Customer Service and Support ",
//                 }}></h2>
//               <p
//                 className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed"
//                 dangerouslySetInnerHTML={{
//                   __html:
//                     banner4Content ||
//                     "Contact us for answers to all of your banking questions.",
//                 }}></p>
//             </div>

//             <div className="mt-8 md:mt-0">
//               <button className="bg-white hover:bg-gray-100 text-[#6B0311] transition-colors font-bold text-xs md:text-sm py-3 px-8 rounded-xs tracking-wider uppercase shadow-md">
//                 Contact Us
//               </button>
//             </div>
//           </div>

//           {/* Map & Office Detail Location info column */}
//           <div className="w-full md:w-[50%] flex flex-col space-y-6">
//             {/* Map Preview Image Placeholder */}
//             <div className="w-full h-48 md:h-52 overflow-hidden rounded-xs shadow-md border border-white/10">
//               <img
//                 src={banner4Img || "/ASImg/map.png"}
//                 alt="Head Office Map"
//                 className="w-full h-full object-cover "
//               />
//             </div>

//             {/* Contact Directory Metadata */}
//             <div className="space-y-4 text-xs md:text-sm tracking-wide">
//               <div>
//                 <h4 className="font-bold text-sm text-white mb-1">
//                   Head Office
//                 </h4>
//                 <p className="text-gray-300 font-light leading-relaxed">
//                   No.(166/168), Pansodan Street Kyauktada Township,
//                   <br />
//                   Yangon, Myanmar.
//                 </p>
//               </div>

//               <div>
//                 <h4 className="font-medium text-white text-xs uppercase mb-0.5">
//                   Email
//                 </h4>
//                 <a
//                   href="mailto:info@mobmyanmar.com"
//                   className="hover:underline text-white font-semibold">
//                   info@mobmyanmar.com
//                 </a>
//               </div>

//               <div>
//                 <h4 className="font-medium text-white text-xs uppercase mb-0.5">
//                   Call us on
//                 </h4>
//                 <p className="text-white font-semibold tracking-wider">
//                   +95 1 246594, 246595, 246596
//                 </p>
//               </div>
//             </div>
//           </div>
//         </div>
//       </div>
//     </>
//   );
// };

// export default AccountService;

import React from "react";
import { useLocation } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import TemplateNo31 from "../Components/HomePage/TemplateNo31";
import ClientRelationshipSection from "../Components/HomePage/ClientRelationshipSection";
import { FaCaretRight } from "react-icons/fa6";
import ImageCard from "../Components/shares/ImageCard";
import { apiClient } from "../api/apiClient";

// Explicit API fetch function for the /null menu_item_id route
const fetchAccountServicesData = async (lng = "en") => {
  const response = await apiClient.get("/page/menu_item_id/null", {
    params: { lng },
  });
  return response.data;
};

const AccountService = () => {
  const location = useLocation();
  const { i18n } = useTranslation();
  const currentLang = i18n.language || "en";

  // 1. Prioritize state passed directly via react-router Link navigation
  const routeStateData = location.state?.serviceData;

  // 2. Fetch from API using 'null' endpoint ONLY if routeStateData is absent (e.g. direct access / refresh)
  const { data: apiResponse, isLoading } = useQuery({
    queryKey: ["account-service-null-data", currentLang],
    queryFn: () => fetchAccountServicesData(currentLang),
    enabled: !routeStateData, // Do not trigger network request if location state exists
    staleTime: 5 * 60 * 1000,
  });

  // Extract raw payload depending on response wrapper
  const rawList = apiResponse?.data || apiResponse;

  // Safely locate the specific page item with slug "accountservice" from the response array
  const fetchedAccountData = Array.isArray(rawList)
    ? rawList.find((item) => item?.slug === "accountservice")
    : rawList?.slug === "accountservice"
      ? rawList
      : null;

  // Final payload resolution: route state -> API item -> null
  const serviceData = routeStateData || fetchedAccountData || null;

  const bannerTitle = serviceData?.banners?.[0]?.name;
  const bannerImg = serviceData?.banners?.[0]?.image_desktop_url;
  const bannerContent =
    serviceData?.banners?.[0]?.content ||
    serviceData?.banners?.[0]?.short_description;

  const categoryName = serviceData?.category?.name;
  const categoryDescription = serviceData?.category?.short_description;
  // console.log(serviceData.posts, "post data");
  const dynamicItems = (serviceData?.posts || []).map((post, i) => {
    const imageIndex = (i % 6) + 1;
    return {
      id: post.id,
      img:
        post.featured_desktop_image ||
        post.featured_mobile_image ||
        `/ASImg/ASImg${imageIndex}.png`,
      title: post.title,
      text: post.content || post.short_description || "",
      readMore: "Read More",
      icon: <FaCaretRight />,
      slug: post.slug,
    };
  });

  const banner2Title = serviceData?.banners?.[1]?.name;
  const banner2Content =
    serviceData?.banners?.[1]?.content ||
    serviceData?.banners?.[1]?.short_description;
  const banner2Img = serviceData?.banners?.[1]?.image_desktop_url;

  const banner3Title = serviceData?.banners?.[2]?.name;
  const banner3Content = serviceData?.banners?.[2]?.content;
  const banner3ShortDescription = serviceData?.banners?.[2]?.short_description;

  const banner4Title = serviceData?.banners?.[3]?.name;
  const banner4Content = serviceData?.banners?.[3]?.content;
  const banner4ShortDescription = serviceData?.banners?.[3]?.short_description;
  const banner4Img = serviceData?.banners?.[3]?.image_desktop_url;

  return (
    <>
      <div className="flex lg:flex-nowrap flex-wrap cusContainer mx-auto justify-center lg:justify-between gap-10 items-center">
        <div className="lg:pr-20 pr-0 px-10 pt-10 lg:pt-0 ">
          <p
            className="text-3xl text-gray-900 font-bold"
            dangerouslySetInnerHTML={{ __html: bannerTitle || "" }}
          />

          <p
            className="pt-4 text-gray-600 text-justify"
            dangerouslySetInnerHTML={{ __html: bannerContent || "" }}
          />
        </div>
        <div className="lg:pt-10">
          <ImageCard Img={bannerImg || "accountServiceImg.png"} />
        </div>
      </div>

      {/* Second section */}
      <TemplateNo31
        text={categoryDescription}
        title={categoryName}
        items={dynamicItems}
      />

      {/* Third section */}
      {/* <ClientRelationshipSection
        img={banner2Img}
        title={banner2Title}
        description={banner2Content}
      /> */}

      {/* Red section */}
      {/* <div className="w-full min-h-[500px] flex flex-col lg:flex-row text-white">
        <div className="w-full lg:w-[35%] bg-[#3A3B3C] p-8 md:p-12 xl:p-16 flex flex-col justify-between">
          <div className="space-y-4 max-w-sm">
            <span
              className="text-[#E5A93B] text-[10px] md:text-xs font-bold tracking-widest uppercase block"
              dangerouslySetInnerHTML={{
                __html: banner3Title || "Ready to Get Started?",
              }}
            />
            <h2
              className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
              dangerouslySetInnerHTML={{
                __html:
                  banner3ShortDescription ||
                  "Open an account with us and experience the convenience of modern banking.",
              }}
            />
            <p
              className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed"
              dangerouslySetInnerHTML={{
                __html: banner3Content || "Open an Account Today.",
              }}
            />
          </div>

          <div className="mt-8 lg:mt-0">
            <button className="bg-[#8A061A] hover:bg-[#6F0413] transition-colors text-white font-bold text-xs md:text-sm py-3 px-8 rounded-3xl tracking-wider uppercase shadow-md">
              Apply Now
            </button>
          </div>
        </div>

        <div className="w-full lg:w-[65%] bg-[#6B0311] p-8 md:p-12 xl:p-16 flex flex-col md:flex-row justify-between gap-12">
          <div className="w-full md:w-[45%] flex flex-col justify-between">
            <div className="space-y-4">
              <span
                className="text-gray-300 text-[10px] md:text-xs font-semibold tracking-widest uppercase block"
                dangerouslySetInnerHTML={{
                  __html: banner4Title || "Customer Support",
                }}
              />
              <h2
                className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
                dangerouslySetInnerHTML={{
                  __html:
                    banner4ShortDescription || "Customer Service and Support",
                }}
              />
              <p
                className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed"
                dangerouslySetInnerHTML={{
                  __html:
                    banner4Content ||
                    "Contact us for answers to all of your banking questions.",
                }}
              />
            </div>

            <div className="mt-8 md:mt-0">
              <button className="bg-white hover:bg-gray-100 text-[#6B0311] transition-colors font-bold text-xs md:text-sm py-3 px-8 rounded-xs tracking-wider uppercase shadow-md">
                Contact Us
              </button>
            </div>
          </div>

          <div className="w-full md:w-[50%] flex flex-col space-y-6">
            <div className="w-full h-48 md:h-52 overflow-hidden rounded-xs shadow-md border border-white/10">
              <img
                src={banner4Img || "/ASImg/map.png"}
                alt="Head Office Map"
                className="w-full h-full object-cover"
              />
            </div>

            <div className="space-y-4 text-xs md:text-sm tracking-wide">
              <div>
                <h4 className="font-bold text-sm text-white mb-1">
                  Head Office
                </h4>
                <p className="text-gray-300 font-light leading-relaxed">
                  No.(166/168), Pansodan Street Kyauktada Township,
                  <br />
                  Yangon, Myanmar.
                </p>
              </div>

              <div>
                <h4 className="font-medium text-white text-xs uppercase mb-0.5">
                  Email
                </h4>
                <a
                  href="mailto:info@mobmyanmar.com"
                  className="hover:underline text-white font-semibold">
                  info@mobmyanmar.com
                </a>
              </div>

              <div>
                <h4 className="font-medium text-white text-xs uppercase mb-0.5">
                  Call us on
                </h4>
                <p className="text-white font-semibold tracking-wider">
                  +95 1 246594, 246595, 246596
                </p>
              </div>
            </div>
          </div>
        </div>
      </div> */}
    </>
  );
};

export default AccountService;
