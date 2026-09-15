import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import RedButton from "../RedButton";
import { config } from "../../../env.config";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
const signInUrl = config.VITE_SIGN_IN_URL;
const TemplateNo43 = ({ blockData, blockDataArray }) => {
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
      className="w-full bg-nude min-h-screen bg-cover bg-bottom bg-no-repeat flex items-center"
      style={{
        backgroundImage: `url(${activeBlock?.category?.featured_mobile_image ||
          "/internetBankingImg/red-bg.svg"
          })`,
      }}>
      <div className="flex flex-col lg:flex-row justify-between items-center gap-10 lg:gap-6 cusContainer overflow-hidden mx-auto px-4 w-full">
        {/* Left column (Text & Badges) */}
        <div className="max-w-[380px] text-center lg:text-left flex flex-col items-center lg:items-start">
          <HeaderText text={activeBlock?.title} className="text-white" />
          <BodyText text={activeBlock?.content} className="text-white" />
          {/* <motion.p
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-white font-bold text-3xl md:text-4xl"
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
                "Enjoy secure, fast, and convenient digital payments, money transfers, and everyday transactions anytime, anywhere with your MOB Wallet.",
            }}
          /> */}

          {/* Badge Container */}
          <motion.div
            variants={motionVariants}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="flex flex-wrap items-center justify-center lg:justify-start gap-3 pt-4 h-auto lg:h-11">
            <a
              href={signInUrl}
              target="_blank"
              className="flex items-center justify-center border border-[#6B001A] rounded-3xl px-3 py-1 md:px-8 md:py-1.5 text-dark-red hover:bg-dark-red bg-white font-medium hover:text-white hover:border-white lg:text-[20px] text-sm transition-colors cursor-pointer min-w-[85px] md:min-w-[100px]">
              <span>Sign in</span>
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

export default TemplateNo43;
