import React from "react";
import { useNavigate } from "react-router-dom";
import RedButton from "../../RedButton";
import { motion } from "framer-motion";
import { scaleUp } from "../../../animation";

const Hero = ({ heroPost }) => {
  const navigate = useNavigate();

  // If there is no specific API post data yet, fall back gracefully
  if (!heroPost) return null;

  const handleHeroClick = () => {
    navigate(heroPost.slug, { state: heroPost.rawData });
  };
  const formatDate = (dateString) => {
    if (!dateString) return "";
    const date = new Date(dateString);

    // Returns format like "June 9, 2026"
    return date.toLocaleDateString("en-US", {
      year: "numeric",
      month: "long",
      day: "numeric",
    });
  };

  return (
    <>
      <div className="bg-nude">
        <div className="cusContainer mx-auto py-10 md:py-25 px-4 md:px-0">
          {/* Dynamic Hero Image */}
          <motion.img
            variants={scaleUp(0.5)}
            initial="hidden"
            whileInView="show"
            src={heroPost.image}
            alt={"Latest news image"}
            className="w-full h-auto max-h-[550px] rounded-lg "
          />

          {/* Categories and Date/Time Meta Row */}
          <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center pt-5 gap-4">
            <div className="flex flex-wrap gap-2 sm:space-x-3 sm:gap-0">
              <RedButton
                text={heroPost.category}
                className="bg-transparent uppercase text-black border hover:text-white cursor-none border-gray-700 text-xs md:text-sm"
              />
            </div>
            <div className="flex items-center space-x-2 text-sm md:text-base text-gray-600">
              {formatDate(heroPost.created_at)}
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

export default Hero;
