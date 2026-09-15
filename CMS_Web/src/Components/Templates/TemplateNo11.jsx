import React from "react";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import RedButton from "../RedButton";
import { scaleUp } from "../../animation";

const TemplateNo11 = ({ blockData }) => {
  const navigate = useNavigate();
  // Guard clause exactly like the Hero component
  if (!blockData) return null;
  // Format data items to align cleanly with Hero's schema shape
  const heroPost = {
    // Fallback fallback configuration matching original template strings
    title:
      blockData.title ||
      blockData.content ||
      blockData.short_description ||
      "Default Activity Title",
    image:
      blockData.featured_desktop_image_left ||
      blockData.featured_desktop_image_right,
    category: blockData.route_url
      ? blockData.route_url.split(",")[0]
      : "Announcements",
    date: blockData.created_at
      ? new Date(blockData.created_at).toLocaleDateString("en-US", {
          month: "short",
          day: "numeric",
          year: "numeric",
        })
      : "July 5, 2026",
    slug: `/post-detail/${blockData.id || 1}`,
    rawData: blockData,
  };
  // console.log(heroPost.rawData, "raw data");
  // console.log(blockData.id, "id data");

  // Click handler matches Hero exactly
  const handleHeroClick = () => {
    navigate(heroPost.slug, { state: heroPost.rawData });
  };

  // Safely split strings for alternative tags if utilizing fallback paths
  const alternativeTags = blockData.route_url
    ? blockData.route_url.split(",")
    : [];

  return (
    <>
      <div className="bg-nude">
        <div className="cusContainer mx-auto py-10 px-4 md:px-0">
          {/* Hero Image */}
          <motion.img
            variants={scaleUp(0.5)}
            initial="hidden"
            whileInView="show"
            src={heroPost.image}
            alt={heroPost.title || "Latest news image"}
            className="w-full h-auto max-h-[600px] object-cover rounded-3xl"
          />

          {/* Categories and Date/Time Meta Row */}
          <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center pt-5 gap-4">
            <div className="flex flex-wrap gap-2 sm:space-x-3 sm:gap-0">
              {blockData ? (
                <RedButton
                  text={heroPost.category}
                  className="bg-transparent uppercase text-black border border-gray-700 text-xs md:text-sm hover:bg-transparent hover:text-black transition-none cursor-default"
                />
              ) : (
                // Map old comma tags if structural fallback is active
                alternativeTags.map((tag, idx) => (
                  <RedButton
                    key={idx}
                    text={tag.trim()}
                    className="bg-transparent uppercase text-black border border-gray-700 text-xs md:text-sm hover:bg-transparent hover:text-black transition-none cursor-default"
                  />
                ))
              )}
            </div>
            <div className="flex items-center space-x-2 text-sm md:text-base text-gray-600">
              <p>{heroPost.date}</p>
            </div>
          </div>

          {/* Title and Action Button Row */}
          <div className="flex flex-col md:flex-row md:justify-between md:items-center py-6 gap-4 border-b border-gray-100">
            <h1
              className="text-lg sm:text-xl md:text-2xl font-bold leading-snug max-w-4xl"
              dangerouslySetInnerHTML={{ __html: heroPost.title }}
            />
            {/* <div className="w-full md:w-auto text-left">
            <RedButton
              text="Read Article"
              className="w-full md:w-auto"
              onClick={handleHeroClick}
            />
          </div> */}
          </div>
        </div>
      </div>
    </>
  );
};

export default TemplateNo11;
