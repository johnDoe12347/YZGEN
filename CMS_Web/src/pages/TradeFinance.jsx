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

const TradeFinance = () => {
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
  const fetchTradeFinanceData = Array.isArray(rawList)
    ? rawList.find((item) => item?.slug === "tradefinance")
    : rawList?.slug === "accountservice"
      ? rawList
      : null;

  const serviceData = routeStateData || fetchTradeFinanceData || null;
  // console.log(serviceData, "trade finance");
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
    </>
  );
};

export default TradeFinance;
