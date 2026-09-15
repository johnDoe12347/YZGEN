import React, { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import CategoryCards from "./Categories";
import Posts from "./Posts";
import Banner from "../Banner";
import { useActivityData } from "../../store/useActivityData"; // Ensure path points correctly to your store folder
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";

const Activity = () => {
  const navigate = useNavigate();
  const { i18n } = useTranslation();
  const state = useActivityData();
  const { fetchActivityData } = useActivityData((s) => s.actions);
  useEffect(() => {
    fetchActivityData(i18n.language);
  }, [i18n.language, fetchActivityData]);

  if (state.isLoading) {
    return <Loading />;
  }

  return (
    <>
      <Banner
        img={
          state.bannerItem?.Img
            ? getDriveImageUrl(state.bannerItem?.Img)
            : "/ActivityImg/ActivityBanner.svg"
        }
        text={state.bannerItem?.Title || "Activities"}
        longtext={
          state.bannerItem?.Text ||
          "Explore our latest activities, events, and insights."
        }
      />
      {/* Coming soon */}
      {/* <div className="cusContainer mx-auto flex justify-center items-center py-20 ">
        <div className="border border-gray-400/20 w-fit py-20 flex flex-col justify-center items-center px-40">
          <p className="text-3xl text-dardBlue font-bold">Coming Soon!</p>
          <p className="text-gray-500">Our Activity will post very soon</p>
        </div>
      </div> */}

      <div className="cusContainer mx-auto p-4 mt-10 font-sans">
        <div className="w-full aspect-[3/1] min-h-[180px] overflow-hidden rounded-sm mb-4  ">
          <img
            src={
              state.heroSectionItem?.Img
                ? getDriveImageUrl(state.heroSectionItem?.Img)
                : "/ActivityImg/activity1.png"
            }
            alt="MMI activity images"
            className="w-full h-full object-cover object-center grayscale-[10%] contrast-[95%]"
          />
        </div>
        <div
          className="space-y-1.5 px-1 cursor-pointer"
          onClick={() => {
            if (state.heroSectionItem?.PostKey) {
              navigate(`/activity/detail`, {
                state: { postId: state.heroSectionItem.PostKey },
              });
            }
          }}>
          <h2 className="text-xl md:text-2xl font-medium tracking-tight text-[#292929] hover:text-gray-700 leading-tight">
            {state.heroSectionItem?.Title ||
              "Collaboration to Develop Industry Expertise"}
          </h2>
          <div className="flex items-center text-xs md:text-sm text-gray-400 font-medium pt-2 tracking-wide">
            <span>{state.heroSectionItem?.Text || "4 Min"}</span>
          </div>
        </div>
      </div>

      {/* Passing arrays from dynamic store states downstream into sub-renderers */}
      {/* <CategoryCards categoriesData={state.categories} /> */}
      <Posts postsData={state.posts} />

      {/* Join Our Team CTA Segment */}
      <section className="w-full bg-white py-8 px-4 font-sans flex flex-col items-center justify-center text-center">
        <div className="max-w-2xl mx-auto flex flex-col items-center">
          <h2 className="md:text-[30px] text-[20px] font-bold text-[#232536] leading-tight tracking-tight mb-4 max-w-md">
            {state.joinTeamItem?.Title ||
              "Join our team to be a part of our story"}
          </h2>
          <p className="text-gray-500 text-base leading-relaxed mb-8 max-w-lg">
            {state.joinTeamItem?.Text ||
              "Lorem ipsum dolor sit amet, consectetur adipiscing elit."}
          </p>

          <button
            onClick={() => navigate("/vacancy")}
            className="bg-gradient-to-b from-purple-300 to-purple-200 hover:from-[#ab47bc] hover:to-[#8e24aa] text-white font-bold px-8 py-3 transition-colors duration-200 shadow-sm ease-in-out cursor-pointer active:scale-[0.98]">
            Join Now
          </button>
        </div>
      </section>
    </>
  );
};

export default Activity;
