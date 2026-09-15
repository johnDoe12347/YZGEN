import React from "react";
import { useMenuItems } from "../Hooks/useMenuItems";
import TemplateNo29 from "./Templates/TemplateNo29";
import Loading from "../Loading";
import PageNotFound from "../pages/PageNotFound";

export default function CareersPage() {
  // 1. Trigger your TanStack useQuery hook
  const { data: apiResponse, isLoading, isError, error } = useMenuItems();
  // console.log(apiResponse, "careers page data");
  if (isLoading) {
    <Loading />;
  }

  if (isError) {
    return <PageNotFound />;
  }

  // 2. Safely find the "Careers" section out of the menu response list
  const menuList = apiResponse?.data || [];
  console.log(menuList, "menu list");
  const careerMenuNode = menuList.find((item) => item.slug === "Careers");
  // 3. Extract the target array (defaults to an empty array if not found)
  const jobCareersData = careerMenuNode ? careerMenuNode.job_careers : [];
  const jobCareerBannerData = careerMenuNode ? careerMenuNode.page : {};

  // 4. Feed the extracted list into your presentation template
  return (
    <TemplateNo29
      dataBLockArray={jobCareersData}
      bannerData={jobCareerBannerData}
    />
  );
}
