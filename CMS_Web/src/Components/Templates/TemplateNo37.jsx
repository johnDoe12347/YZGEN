import React from "react";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";

// Hardcoded fallback data to keep the interface functional if post arrays are empty
// const defaultSteps = [
//   {
//     stepNumber: 1,
//     description:
//       "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
//     icon: "/smartBankingImg/openingStep1.svg",
//   },
//   {
//     stepNumber: 2,
//     description:
//       "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
//     icon: "/smartBankingImg/openingStep2.svg",
//   },
//   {
//     stepNumber: 3,
//     description:
//       "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
//     icon: "/smartBankingImg/openingStep3.svg",
//   },
// ];

const TemplateNo37 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();
  // console.log(blockData, "template no 37");
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // 3. Map display items to use database post payloads or fallback to defaults
  const displayItems =
    postsData.length > 0
      ? postsData.map((post, i) => ({
        id: post.id,
        stepNumber: post.title,
        description: post.short_description || post.content,
        icon:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          `/smartBankingImg/openingStep${(i % 3) + 1}.svg`,
        rawData: post,
      }))
      : "";
  const bgUrl =
    activeBlock?.featured_desktop_image_left ||
    activeBlock?.featured_desktop_image_right ||
    "/smartBankingImg/openingStepBgImg.svg";

  return (
    <section className="bg-nude py-14 px-4 md:px-0">
      <div className="cusContainer mx-auto">
        {/* Main Banner Container with Custom Background Asset */}
        <div
          className="bg-no-repeat bg-center w-full h-full text-center relative bg-none md:bg-[image:var(--bg-url)]"
          style={{ "--bg-url": `url('${bgUrl}')` }}>
          {/* Banner Main Title */}
          {/* <motion.h2
            variants={fadeUp(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-2xl lg:text-3xl pt-10 font-bold md:text-white text-dark-red tracking-wide "
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.category?.name ||
                "Open MOB Mobile Banking Account",
            }}
          /> */}
          <HeaderText text={activeBlock?.category?.name} className="text-white" />

          {/* Floating Cards Container Grid - Kept exact original relative position offsets */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 max-w-5xl mx-auto mt-4 transform translate-y-6 relative z-20">
            {displayItems.map((step, i) => (
              <motion.div
                variants={fadeIn(0.2 * i, step.id)}
                initial="hidden"
                whileInView="show"
                key={step.id || step.stepNumber || i}
                // onClick={() => {
                //   if (step.rawData) {
                //     navigate(`/post-detail/${step.id}`, {
                //       state: step.rawData,
                //     });
                //   }
                // }}
                className={`bg-white p-6 md:p-8 shadow-xl flex flex-col items-center justify-between text-center border border-gray-100 transition-transform duration-200 hover:-translate-y-1 rounded-4xl `}>
                <img
                  src={step.icon}
                  alt="opening step image"
                  className="object-contain"
                />
                <h3
                  className=" font-bold text-[#1E293B] uppercase  mb-3"
                  dangerouslySetInnerHTML={{ __html: step.stepNumber }}></h3>
                <p
                  className="text-base text-gray-500 dynamic-content text-justify"
                  dangerouslySetInnerHTML={{ __html: step.description }}
                />
              </motion.div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo37;
