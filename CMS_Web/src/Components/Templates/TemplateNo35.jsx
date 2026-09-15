import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { config } from "../../../env.config";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

// const playStoreUrl = import.meta.env.VITE_PLAY_STORE_URL;
// const appStoreUrl = import.meta.env.VITE_APP_STORE_URL;
// const huaweiStoreUrl = import.meta.env.VITE_HUAWEI_STORE_URL;
const playStoreUrl = config.VITE_PLAY_STORE_URL;
const appStoreUrl = config.VITE_APP_STORE_URL;
const huaweiStoreUrl = config.VITE_HUAWEI_STORE_URL;
const TemplateNo35 = ({ blockData, blockDataArray }) => {
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // Fallback array if no dynamic post content exists yet
  const defaultFeatures = [
    "Instant transactions",
    "Payments worldwide",
    "Saving accounts",
    "100% mobile banking",
  ];
  const motionVariants =
    typeof fadeUp === "function"
      ? fadeUp(0.5)
      : {
        hidden: { opacity: 0, y: 20 },
        show: { opacity: 1, y: 0, transition: { duration: 0.5 } },
      };

  return (
    <section className="bg-nude py-12 px-4 md:px-8 ">
      <div className="cusContainer mx-auto">
        {/* Main Maroon Container Card - Kept exact original styling */}
        <div className="bg-dark-red rounded-2xl p-8 md:p-12 lg:p-16 text-white grid grid-cols-1 lg:grid-cols-12 gap-12 items-center overflow-hidden relative min-h-[480px]">
          {/* Left Side Content Column */}
          <div className="lg:col-span-7 flex flex-col justify-center space-y-6 z-10">
            {/* <motion.h2
              variants={fadeInFL(0.1)}
              initial="hidden"
              whileInView="show"
              className="text-3xl md:text-4xl  font-bold tracking-tight leading-tight"
              dangerouslySetInnerHTML={{
                __html: activeBlock?.title || "One app.<br />One banking.",
              }}
            /> */}
            <HeaderText text={activeBlock?.title} className="text-white" />
            <BodyText text={activeBlock?.content} className="text-white" />
            {/* <motion.p
              variants={fadeInFL(0.2)}
              initial="hidden"
              whileInView="show"
              className="text-sm md:text-base lg:text-lg text-white/80 max-w-lg leading-relaxed font-light dynamic-content"
              dangerouslySetInnerHTML={{
                __html:
                  activeBlock?.content ||
                  "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna.",
              }}
            />    */}

            {/* Features Checkbox Grid */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 pt-2">
              {postsData.length > 0
                ? postsData.map((post, index) => (
                  <motion.div
                    variants={fadeUp(0.1 * index, post.id)}
                    initial="hidden"
                    whileInView="show"
                    key={post.id}
                    className="flex items-center space-x-3">
                    {/* Yellow Check Icon */}
                    <div className="flex-shrink-0 w-5 h-5 bg-[#E6B022] rounded-full flex items-center justify-center">
                      <svg
                        className="w-3 h-3 text-[#7A0016] font-bold"
                        fill="none"
                        stroke="currentColor"
                        strokeWidth="3"
                        viewBox="0 0 24 24">
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          d="M5 13l4 4L19 7"
                        />
                      </svg>
                    </div>
                    <span
                      className="text-sm lg:text-base font-medium tracking-wide text-white/90 text-left"
                      dangerouslySetInnerHTML={{ __html: post.title }}
                    />
                  </motion.div>
                ))
                : defaultFeatures.map((feature, idx) => (
                  <div key={idx} className="flex items-center space-x-3">
                    <div className="flex-shrink-0 w-5 h-5 bg-[#E6B022] rounded-full flex items-center justify-center">
                      <svg
                        className="w-3 h-3 text-[#7A0016] font-bold"
                        fill="none"
                        stroke="currentColor"
                        strokeWidth="3"
                        viewBox="0 0 24 24">
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          d="M5 13l4 4L19 7"
                        />
                      </svg>
                    </div>
                    <span className="text-sm font-medium tracking-wide text-white/90">
                      {feature}
                    </span>
                  </div>
                ))}
            </div>

            {/* App Badges Container */}
            <motion.div
              variants={motionVariants}
              initial="hidden"
              whileInView="show"
              viewport={{ once: true }}
              className="flex flex-wrap items-center justify-center lg:justify-start gap-3 pt-4 h-auto lg:h-11">
              <a
                href={playStoreUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="h-11">
                <img
                  src="/playStore.svg"
                  alt="Get it on Google Play"
                  className="h-full w-auto object-contain"
                />
              </a>

              <a
                href={appStoreUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="h-11">
                <img
                  src="/appStore.svg"
                  alt="Available on the App Store"
                  className="h-full w-auto object-contain"
                />
              </a>

              <a
                href={huaweiStoreUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="h-11">
                <img
                  src="/appGallery.svg"
                  alt="Explore it on AppGallery"
                  className="h-full w-auto object-contain"
                />
              </a>
            </motion.div>
          </div>

          {/* Right Side Mockup Phone Column */}
          <motion.div
            variants={fadeUp(0.4)}
            initial="hidden"
            whileInView="show"
            className="lg:col-span-5 flex justify-center lg:justify-end relative mt-6 lg:mt-0 z-10">
            <img
              src={
                activeBlock?.category?.featured_desktop_image ||
                "/smartBankingImg/phone.png"
              }
              alt={activeBlock?.category?.name || "Smart Banking Img"}
              className="border-5 border-black rounded-[40px] translate-y-25"
            />
          </motion.div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo35;
