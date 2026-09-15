import React from "react";
import { useNavigate } from "react-router-dom";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import { cleanDescription } from "../../utils/cleanHtml";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo45 = ({ blockData, blockDataArray }) => {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  // console.log(activeBlock, "active block (Template 45)");
  const stepsData = activeBlock?.posts || [];
  const hasRealData = stepsData.length > 0;
  const displayItems = hasRealData
    ? stepsData.map((step, idx) => ({
        title: step.title,
        description: step.short_description || step.content,
        icon:
          step.featured_desktop_image ||
          step.featured_mobile_image ||
          `/loanImg/loanStep${(idx % 4) + 1}.svg`,
        slug: `/post-detail/${step.id}`,
        rawData: step,
      }))
    : "";

  const navigate = useNavigate();

  const exploreMoreRoute =
    activeBlock?.category?.show_more_label &&
    activeBlock.category.show_more_label !== "-"
      ? activeBlock.category.show_more_label
      : "/loan-form";

  return (
    <section className="bg-nude py-16 px-4 md:px-8">
      <div className="cusContainer mx-auto text-center 2xl:h-[600px] xl:h-[500px] 2xl:pt-20 pt-0">
        {/* Header Elements */}
        <HeaderText text={activeBlock?.title} />
        <BodyText text={activeBlock?.short_description} />
        {/* {cleanDescription(activeBlock?.short_description) !== "-" && (
          <motion.p
            variants={fadeUp(0.2)}
            initial="hidden"
            whileInView="show"
            className="mt-3 text-sm md:text-base lg:text-lg text-gray-600 font-medium max-w-xl mx-auto dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.short_description ||
                "Start or Expand your Business with Arizona Bank's Exclusive Business Loans",
            }}
          />
        )} */}

        {/* Dynamic Card Grid Layout */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mt-12 text-left">
          {displayItems.map((step, index) => (
            <motion.div
              variants={fadeIn(0.2 * index, step.id)}
              initial="hidden"
              whileInView="show"
              key={step.stepNumber}
              className="bg-white p-6 rounded-lg shadow-sm flex flex-col justify-between border border-gray-100 transition-all duration-200 hover:shadow-md">
              <div>
                {/* Icon Container */}
                <div className="mb-4 h-12 w-12 flex items-center justify-start">
                  <img
                    src={step.icon}
                    alt="loan stage icon"
                    className="object-contain max-h-full"
                  />
                </div>

                {/* Step Indicator */}
                {/* <span className="text-xs font-semibold uppercase tracking-wider text-[#800020]/80">
                  Step {step.stepNumber}
                </span> */}

                {/* Title */}
                <h3
                  className="text-lg font-bold text-gray-800 mt-3 mb-4 leading-snug min-h-[3.5rem] html-title-container"
                  dangerouslySetInnerHTML={{ __html: step.title }}
                />
                {/* Description */}
                <p
                  className="text-sm md:text-base text-gray-500  dynamic-content"
                  dangerouslySetInnerHTML={{ __html: step.description }}
                />
              </div>
            </motion.div>
          ))}
        </div>

        {/* Action Button Section Footer */}
        {/* <div className="mt-12 flex justify-center">
          <RedButton
            text={activeBlock?.category?.button_text || "Apply Loan"}
            onClick={() => {
              navigate(exploreMoreRoute, {
                state: { allData: activeBlock },
              });
            }}
          />
        </div> */}
      </div>
    </section>
  );
};

export default TemplateNo45;
