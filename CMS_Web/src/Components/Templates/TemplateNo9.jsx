import React, { useState } from "react";
import { AnimatePresence, motion } from "framer-motion";
import { fadeIn, fadeUp } from "../../animation";
import { stripHtml } from "../../utils/scriptHtml";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

// Local static fallback mock data array collection structure
const MOCK_AWARDS_DATA = [
  {
    id: 1,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward1.svg",
    year: "2023",
  },
  {
    id: 2,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward2.svg",
    year: "2024",
  },
  {
    id: 3,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward3.svg",
    year: "2025",
  },
  {
    id: 4,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward4.svg",
    year: "2025",
  },
  {
    id: 5,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward1.svg",
    year: "2026",
  },
  {
    id: 6,
    title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
    img: "/awardsImg/reward1.svg",
    year: "2026",
  },
];

export default function TemplateNo9({ blockData, blockDataArray }) {
  // console.log(blockData, "active block template 9");
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  const [selectedImage, setSelectedImage] = useState(null);
  // 2. Extract the posts array safely from the parent object
  const postsData = activeBlock?.posts || [];
  const hasRealData = postsData.length > 0;
  // console.log(hasRealData);
  // 3. Map display items from the nested posts schema matching Template 13's structure
  const displayItems = hasRealData
    ? postsData.map((post) => ({
        id: post.id,
        title: post.title,
        img:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          "/awardsImg/reward1.svg",
        description: post.short_description,
      }))
    : MOCK_AWARDS_DATA;

  // 4. Extract section title cleanly from the category context
  const sectionTitle = activeBlock?.category?.name || "Default Awards";

  return (
    <section className="bg-nude py-16 px-4 text-center select-none w-full overflow-hidden">
      <div className="cusContainer mx-auto md:px-20 px-4">
        {/* {sectionTitle && (
          <h2
            className="text-3xl font-extrabold text-gray-900 leading-tight tracking-tight uppercase"
            dangerouslySetInnerHTML={{ __html: sectionTitle }}
          />
        )} */}

        <HeaderText text={sectionTitle} />
        <BodyText text={activeBlock?.category?.short_description} />

        {/* Subtitle Context */}
        {/* <motion.p
          variants={fadeUp(0.6)}
          initial="hidden"
          whileInView="show"
          className="text-neutral-600 text-sm md:text-base lg:text-lg font-normal max-w-xl mx-auto mb-16 dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.category?.short_description ||
              "We help businesses and customers achieve more",
          }}
        /> */}

        {/* Five-Column Wreath Layout Grid Wrapper */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-y-12 gap-x-6 justify-center items-center">
          {displayItems.map((award, index) => (
            <motion.div
              variants={fadeIn(0.1 * (index % 6))}
              initial="hidden"
              whileInView="show"
              key={award.id || index}
              className="flex flex-col items-center justify-start h-full group p-2">
              <div
                onClick={() => setSelectedImage(award.img)}
                className="w-48 h-48 lg:w-52 lg:h-52 mb-4 flex items-center justify-center transition-transform duration-300 group-hover:scale-105 cursor-pointer shrink-0">
                <img
                  src={award.img}
                  alt="Award Img"
                  className="max-w-full max-h-full object-contain"
                  onError={(e) => {
                    e.currentTarget.src = "/awardsImg/reward1.svg";
                  }}
                />
              </div>

              {/* 2. TEXT CONTAINER WITH FIXED MIN-HEIGHT FOR TITLES */}
              <div className="flex flex-col items-center text-center w-full">
                <h4
                  className="text-gray-900 font-bold text-sm md:text-lg tracking-tight leading-snug min-h-[3rem] flex items-start justify-center line-clamp-3 px-1"
                  dangerouslySetInnerHTML={{
                    __html: stripHtml(award.title || ""),
                  }}
                />

                <p
                  className="text-gray-500 font-medium text-sm md:text-base mt-1 dynamic-content line-clamp-2"
                  dangerouslySetInnerHTML={{
                    __html: award.description || award.year || "",
                  }}
                />
              </div>
            </motion.div>
          ))}

          {/* Image Modal Lightbox */}
          <AnimatePresence>
            {selectedImage && (
              <motion.div
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                exit={{ opacity: 0 }}
                onClick={() => setSelectedImage(null)}
                className="fixed inset-0 z-50 flex items-center justify-center bg-black/80 backdrop-blur-sm p-4 cursor-zoom-out">
                <motion.div
                  initial={{ scale: 0.8, opacity: 0 }}
                  animate={{ scale: 1, opacity: 1 }}
                  exit={{ scale: 0.8, opacity: 0 }}
                  onClick={(e) => e.stopPropagation()}
                  className="relative max-w-3xl max-h-[85vh] bg-white p-4 rounded-2xl shadow-2xl flex items-center justify-center">
                  {/* Close Button */}
                  <button
                    onClick={() => setSelectedImage(null)}
                    className="absolute -top-3 -right-3 bg-red-600 text-white rounded-full p-2 shadow-lg hover:bg-red-700 transition cursor-pointer">
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      className="h-5 w-5"
                      viewBox="0 0 20 20"
                      fill="currentColor">
                      <path
                        fillRule="evenodd"
                        d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z"
                        clipRule="evenodd"
                      />
                    </svg>
                  </button>

                  {/* Preview Image */}
                  <img
                    src={selectedImage}
                    alt="Enlarged Award Preview"
                    className="max-h-[75vh] w-auto object-contain rounded-lg"
                    onError={(e) => {
                      e.target.src = "/awardsImg/reward1.svg";
                    }}
                  />
                </motion.div>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </div>
    </section>
  );
}
