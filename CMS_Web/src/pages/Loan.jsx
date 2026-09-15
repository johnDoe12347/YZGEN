// import React, { useState } from "react";
// import TemplateNo31 from "../Components/HomePage/TemplateNo31";
// import { FaCaretRight } from "react-icons/fa6";
// import BusinessLoanSteps from "../Components/BusinessLoanSteps";
// import AccountOpeningSteps from "./AccountOpeningSteps";
// import { useLocation, Navigate } from "react-router-dom";
// import ImageCard from "../Components/shares/ImageCard";

// const loanItems = [
//   {
//     img: "loanImg/loanItem1.png",
//     title: "Term loan",
//     text: "Secure financing with flexible repayment terms to help achieve your personal or business goals.",
//     icon: <FaCaretRight />,
//   },
//   {
//     img: "loanImg/loanItem2.png",
//     title: "Supply Chain Financing",
//     text: "Improve cash flow with flexible financing solutions that support every stage of your supply chain.",
//     icon: <FaCaretRight />,
//   },
//   {
//     img: "loanImg/loanItem3.png",
//     title: "hire purchase",
//     text: "Own the assets you need with flexible installment plans and convenient repayment options.",
//     icon: <FaCaretRight />,
//   },
//   {
//     img: "loanImg/loanItem4.png",
//     title: "JICA SME Two Step Loan",
//     text: "Affordable financing to support the growth and development of small and medium-sized enterprises.",
//     icon: <FaCaretRight />,
//   },
//   {
//     img: "loanImg/loanItem5.png",
//     title: "Education Loan",
//     text: "Flexible financing to support your education and help you achieve your academic goals.",
//     icon: <FaCaretRight />,
//   },
//   {
//     img: "loanImg/loanItem6.png",
//     title: "Government & Commercial Staff Loan",
//     text: "Enjoy affordable financing with flexible repayment options designed for government staffs. ",
//     icon: <FaCaretRight />,
//   },
// ];

// const Loan = () => {
//   const location = useLocation();
//   const [serviceData] = useState(() => {
//     const routeStateData = location.state?.serviceData;
//     if (routeStateData) {
//       try {
//         localStorage.setItem("loanServiceData", JSON.stringify(routeStateData));
//       } catch (e) {
//         console.error("Could not save serviceData to localStorage", e);
//       }
//       return routeStateData;
//     }

//     // Try reading saved data if user refreshed or navigated directly to /loans
//     try {
//       const savedData = localStorage.getItem("loanServiceData");
//       return savedData ? JSON.parse(savedData) : null;
//     } catch (e) {
//       console.error("Could not parse serviceData from localStorage", e);
//       return null;
//     }
//   });
//   if (!serviceData) {
//     return <Navigate to="/home" replace />;
//   }

//   // Safe property extraction using optional chaining
//   const bannerTitle = serviceData?.banners?.[0]?.name || "Loan Services";
//   const bannerImg = serviceData?.banners?.[0]?.image_desktop_url;
//   const bannerContent =
//     serviceData?.banners?.[0]?.content ||
//     serviceData?.banners?.[0]?.short_description ||
//     "";
//   const categoryName = serviceData?.category?.name || "";
//   const categoryDescription = serviceData?.category?.short_description || "";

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

//   return (
//     <>
//       <div className="flex cusContainer flex-wrap lg:flex-nowrap mx-auto justify-center xl:justify-between gap-10 p-10 items-center">
//         <div className="lg:pr-20 pr-0">
//           <p
//             className="text-3xl text-gray-900 font-bold"
//             dangerouslySetInnerHTML={{ __html: bannerTitle }}
//           />

//           <p
//             className="pt-4 text-gray-600 text-justify"
//             dangerouslySetInnerHTML={{ __html: bannerContent }}
//           />
//         </div>
//         <div>
//           <ImageCard Img={bannerImg || "/loanImg/loan.png"} />
//         </div>
//       </div>

//       {/* Second Section */}
//       <TemplateNo31
//         text={categoryDescription}
//         title={categoryName}
//         items={dynamicItems}
//       />

//       {/* Third Section */}
//       <BusinessLoanSteps />
//       {/* Fourth section */}
//       {/* <AccountOpeningSteps /> */}
//     </>
//   );
// };

// export default Loan;

import React from "react";
import { useLocation } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { useTranslation } from "react-i18next";
import { FaCaretRight } from "react-icons/fa6";
import TemplateNo31 from "../Components/HomePage/TemplateNo31";
import BusinessLoanSteps from "../Components/BusinessLoanSteps";
import AccountOpeningSteps from "./AccountOpeningSteps";
import ImageCard from "../Components/shares/ImageCard";
import { apiClient } from "../api/apiClient";

const fetchLoanServicesData = async (lng = "en") => {
  const response = await apiClient.get("/page/menu_item_id/null", {
    params: { lng },
  });
  return response.data;
};

const Loan = () => {
  const location = useLocation();
  const { i18n } = useTranslation();
  const currentLang = i18n.language || "en";

  const routeStateData = location.state?.serviceData;
  const { data: apiResponse, isLoading } = useQuery({
    queryKey: ["loan-service-null-data", currentLang],
    queryFn: () => fetchLoanServicesData(currentLang),
    enabled: !routeStateData, // Skip network request if router state exists
    staleTime: 5 * 60 * 1000,
  });

  const rawList = apiResponse?.data || apiResponse;
  const fetchedLoanData = Array.isArray(rawList)
    ? rawList.find((item) => item?.slug === "loans")
    : rawList?.slug === "loans"
      ? rawList
      : null;

  // Final payload resolution: route state -> API item -> null
  const serviceData = routeStateData || fetchedLoanData || null;

  // Loading state during API fallback
  if (isLoading && !serviceData) {
    return (
      <div className="flex justify-center items-center min-h-[400px]">
        <p className="text-gray-600 font-medium">Loading Loan Services...</p>
      </div>
    );
  }

  // Error / Not Found state
  if (!serviceData) {
    return (
      <div className="flex justify-center items-center min-h-[400px]">
        <p className="text-red-600 font-medium">Unable to load page data.</p>
      </div>
    );
  }

  // Safe property extraction
  const bannerTitle =
    serviceData?.banners?.[0]?.name || serviceData?.title || "Loan Services";
  const bannerImg = serviceData?.banners?.[0]?.image_desktop_url;
  const bannerContent =
    serviceData?.banners?.[0]?.content ||
    serviceData?.banners?.[0]?.short_description ||
    serviceData?.short_description ||
    "";
  const categoryName = serviceData?.category?.name || "";
  const categoryDescription = serviceData?.category?.short_description || "";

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

  return (
    <>
      <div className="flex cusContainer flex-wrap lg:flex-nowrap mx-auto justify-center xl:justify-between gap-10 p-10 items-center">
        <div className="lg:pr-20 pr-0">
          <p
            className="text-3xl text-gray-900 font-bold"
            dangerouslySetInnerHTML={{ __html: bannerTitle }}
          />

          <p
            className="pt-4 text-gray-600 text-justify"
            dangerouslySetInnerHTML={{ __html: bannerContent }}
          />
        </div>
        <div>
          <ImageCard Img={bannerImg || "/loanImg/loan.png"} />
        </div>
      </div>

      {/* Second Section */}
      <TemplateNo31
        text={categoryDescription}
        title={categoryName}
        items={dynamicItems}
      />

      {/* Third Section */}
      <BusinessLoanSteps />

      {/* Fourth section */}
      {/* <AccountOpeningSteps /> */}
    </>
  );
};

export default Loan;
