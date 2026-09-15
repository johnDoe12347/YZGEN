import React, { useState } from "react";
import {
  FaArrowRightLong,
  FaChevronRight,
  FaChevronLeft,
} from "react-icons/fa6";
import RedButton from "../RedButton";
import { motion, AnimatePresence } from "framer-motion";
import { fadeUp } from "../../animation";
import ImageCard from "../shares/ImageCard";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
import { useNavigate } from "react-router-dom";

// Fallback items
const fallbackAnnouncements = [
  {
    id: 1,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement.png",
    route_url: "Read More",
  },
  {
    id: 2,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement1.png",
    route_url: "Read More",
  },
  {
    id: 3,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement2.png",
    route_url: "Read More",
  },
  {
    id: 4,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement.png",
    route_url: "Read More",
  },
  {
    id: 5,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement1.png",
    route_url: "Read More",
  },
  {
    id: 6,
    title: "ငွေသားထုတ်ယူနိုင်သည့် ပမာဏ တိုးမြှင့်ပေးခြင်း",
    featured_desktop_image_left: "news/announcement2.png",
    route_url: "Read More",
  },
];
export default function TemplateNo6({ blockData, blockDataArray }) {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  const postsData = activeBlock?.posts || [];
  const hasRealData = postsData.length > 0;
  console.log(activeBlock);

  const displayItems = hasRealData
    ? postsData.slice(0.6).map((post) => ({
        id: post.id,
        category: activeBlock?.title || "Our Activity & Blogs",
        title: post.title,
        short_description: post.short_description,
        featured_desktop_image_left:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          "news/announcement.png",
        route_url: `/post-detail/${post.id}`,
        rawData: post,
      }))
    : fallbackAnnouncements;

  const navigate = useNavigate();

  // --- SLIDER STATE & LOGIC ---
  const [currentIndex, setCurrentIndex] = useState(0);
  const visibleCount = 3;

  // Boundary checks
  const isPrevDisabled = currentIndex === 0;
  const isNextDisabled = currentIndex >= displayItems.length - visibleCount;

  const handleNext = () => {
    if (!isNextDisabled) {
      setCurrentIndex((prev) => prev + 1);
    }
  };

  const handlePrev = () => {
    if (!isPrevDisabled) {
      setCurrentIndex((prev) => prev - 1);
    }
  };

  const visibleItems = displayItems.slice(
    currentIndex,
    currentIndex + visibleCount,
  );

  const handleCardClick = (item) => {
    if (hasRealData) {
      navigate(item.route_url, { state: item.rawData });
    }
  };

  const exploreMoreRoute =
    activeBlock?.category?.show_more_label &&
    activeBlock.category.show_more_label !== "-"
      ? activeBlock.category.show_more_label
      : "/";

  const sectionTitle =
    activeBlock?.category?.name || "Our Activity<br/>& Blogs";

  if (!activeBlock && (!blockDataArray || blockDataArray.length === 0))
    return null;

  const truncateText = (html, maxLength = 110) => {
    if (!html) return "";
    const cleanText = html.replace(/<[^>]*>?/gm, "").trim();
    if (cleanText.length <= maxLength) return cleanText;
    return cleanText.substring(0, maxLength).trim() + "...";
  };

  return (
    <div className="bg-nude  flex items-center py-12 px-4 sm:px-8 lg:px-12 overflow-hidden">
      <div className="cusContainer mx-auto w-full">
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-8 items-center">
          {/* Left Column: Heading & Button */}
          <div className="lg:col-span-3 flex flex-col justify-center items-start space-y-8">
            <motion.h2
              variants={fadeUp(0.3)}
              initial="hidden"
              whileInView="show"
              className="text-3xl md:text-4xl font-extrabold text-[#7A1D2E] leading-tight"
              dangerouslySetInnerHTML={{ __html: sectionTitle }}
            />

            <motion.div
              variants={fadeUp(0.5)}
              initial="hidden"
              whileInView="show">
              <RedButton
                text="EXPLORE MORE OUR ACTIVITIES"
                onClick={() => {
                  navigate(exploreMoreRoute, {
                    state: { allData: activeBlock },
                  });
                }}
              />
            </motion.div>
          </div>

          {/* Right Column: Carousel Area */}
          <div className="lg:col-span-9 flex flex-col items-center">
            {/* Cards Grid Container */}
            <div className="w-full relative min-h-[420px]">
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 w-full">
                <AnimatePresence mode="popLayout">
                  {visibleItems.map((item, index) => (
                    <motion.div
                      key={item.id}
                      initial={{ opacity: 0, y: 15 }}
                      animate={{ opacity: 1, y: 0 }}
                      exit={{ opacity: 0, y: -15 }}
                      transition={{
                        duration: 0.35,
                        ease: "easeInOut",
                        delay: index * 0.08,
                      }}
                      onClick={() => handleCardClick(item)}
                      className="bg-transparent rounded-3xl overflow-hidden shadow-sm hover:shadow-xl transition-shadow duration-300 flex flex-col justify-between cursor-pointer border border-[#E9DFCB]">
                      {/* Card Header & Text */}
                      <div className="p-6 flex flex-col justify-between space-y-4">
                        <h3
                          className="text-lg lg:text-xl font-bold text-gray-900 line-clamp-2 leading-snug"
                          dangerouslySetInnerHTML={{ __html: item.title }}
                        />
                        <p className="text-sm md:text-base lg:text-lg text-gray-500 leading-relaxed mb-4 line-clamp-2 dynamic-content">
                          {truncateText(item.short_description, 110)}
                        </p>

                        <button
                          className="inline-flex items-center text-xs font-extrabold text-[#7A1D2E] uppercase tracking-wider hover:opacity-80 transition-opacity self-start space-x-2"
                          onClick={(e) => {
                            e.stopPropagation();
                            handleCardClick(item);
                          }}>
                          <span>READ MORE</span>
                          <FaArrowRightLong className="text-sm" />
                        </button>
                      </div>

                      {/* Card Image Area */}
                      <div className="w-full px-2 pb-2">
                        <div className="rounded-2xl overflow-hidden bg-white">
                          <img
                            src={item.featured_desktop_image_left}
                            alt={item.title || "Activity image"}
                            className="w-full h-[220px] object-cover object-center"
                          />
                        </div>
                      </div>
                    </motion.div>
                  ))}
                </AnimatePresence>
              </div>
            </div>

            {/* Responsive Controls Bar with Disabled States */}
            <div className="flex items-center justify-center w-full space-x-3 mt-6 pr-2">
              <button
                onClick={handlePrev}
                disabled={isPrevDisabled}
                aria-label="Previous slide"
                className={`w-10 h-10 rounded-full bg-[#7A1D2E] text-white flex items-center justify-center transition-all shadow-md ${
                  isPrevDisabled
                    ? "opacity-40 cursor-not-allowed pointer-events-none"
                    : "hover:bg-[#5C1421] active:scale-95 cursor-pointer"
                }`}>
                <FaChevronLeft className="text-sm" />
              </button>

              <button
                onClick={handleNext}
                disabled={isNextDisabled}
                aria-label="Next slide"
                className={`w-10 h-10 rounded-full bg-[#7A1D2E] text-white flex items-center justify-center transition-all shadow-md ${
                  isNextDisabled
                    ? "opacity-40 cursor-not-allowed pointer-events-none"
                    : "hover:bg-[#5C1421] active:scale-95 cursor-pointer"
                }`}>
                <FaChevronRight className="text-sm" />
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
