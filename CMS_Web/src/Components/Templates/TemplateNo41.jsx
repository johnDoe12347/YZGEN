import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import { config } from "../../../env.config";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
// const playStoreUrl = import.meta.env.VITE_PLAY_STORE_URL;
// const appStoreUrl = import.meta.env.VITE_APP_STORE_URL;
// const huaweiStoreUrl = import.meta.env.VITE_HUAWEI_STORE_URL;
const playStoreUrl = config.VITE_PLAY_STORE_URL;
const appStoreUrl = config.VITE_APP_STORE_URL;
const huaweiStoreUrl = config.VITE_HUAWEI_STORE_URL;
const TemplateNo41 = ({ blockData, blockDataArray }) => {
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  const motionVariants =
    typeof fadeUp === "function"
      ? fadeUp(0.5)
      : {
        hidden: { opacity: 0, y: 20 },
        show: { opacity: 1, y: 0, transition: { duration: 0.5 } },
      };

  return (
    <div
      className="w-full bg-nude min-h-screen bg-cover bg-bottom bg-no-repeat py-12 lg:py-10 flex items-center"
      style={{
        backgroundImage: `url(${activeBlock?.category?.featured_mobile_image ||
          "/smartBankingImg/header-bg.svg"
          })`,
      }}>
      <div className="flex flex-col lg:flex-row justify-between items-center gap-10 lg:gap-6 cusContainer overflow-hidden mx-auto px-4 w-full">
        {/* Left column (Text & Badges) */}
        <div className="md:w-[500px] w-full text-center lg:text-left flex flex-col items-center lg:items-start">
          {/* <motion.p
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-white font-bold text-3xl lg:text-4xl"
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.title || "Oriental Pay Wallet Powered by MOB",
            }}
          />
          <motion.p
            variants={fadeInFL(0.2)}
            initial="hidden"
            whileInView="show"
            className="py-6 lg:py-10 text-white text-sm lg:text-lg font-light leading-relaxed dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.content ||
                activeBlock?.short_description ||
                "Enjoy secure, fast, and convenient digital payments, money transfers, and everyday transactions anytime, anywhere with your MOB Wallet.",
            }}
          /> */}
          <HeaderText text={activeBlock?.title} className="text-white" />
          <BodyText text={activeBlock?.content || activeBlock?.short_description} className="text-white" />

          {/* Badge Container */}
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

        {/* Right column (Illustration Artwork Mockup) */}
        <motion.div
          variants={fadeInFR(0.1)}
          initial="hidden"
          whileInView="show"
          className="w-full lg:w-auto flex justify-center max-w-sm sm:max-w-md lg:max-w-none">
          <img
            src={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right ||
              "/smartBankingImg/mobileWallet.svg"
            }
            alt={activeBlock?.category?.name || "mobile wallet"}
            className="w-full h-auto max-h-[400px] sm:max-h-[500px] lg:max-h-[700px] object-contain"
          />
        </motion.div>
      </div>
    </div>
  );
};

export default TemplateNo41;
