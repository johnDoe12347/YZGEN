import React from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";

const OrientalPayBanner = () => {
  return (
    <div className="w-full min-h-screen bg-[url('/smartBankingImg/header-bg.svg')] bg-cover bg-bottom bg-no-repeat py-12 lg:py-10 flex items-center">
      <div className="flex flex-col lg:flex-row justify-between items-center gap-10 lg:gap-6 cusContainer mx-auto px-4 w-full">
        {/* Left column (Text & Badges) - Added responsive alignment to keep text look neat on small layouts */}
        <div className="max-w-[380px] text-center lg:text-left flex flex-col items-center lg:items-start">
          <p className="text-white font-bold text-3xl">
            Oriental Pay Wallet Powered by MOB
          </p>
          <p className="py-6 lg:py-10 text-white text-sm lg:text-base">
            Enjoy secure, fast, and convenient digital payments, money
            transfers, and everyday transactions anytime, anywhere with your MOB
            Wallet.
          </p>

          {/* Badge Container: Allowed flexing/wrapping for extremely small devices */}
          <motion.div
            variants={fadeUp(0.5)}
            initial="hidden"
            whileInView="show"
            className="flex flex-wrap items-center justify-center lg:justify-start gap-3 pt-4 h-auto lg:h-11">
            <a
              href="#"
              target="_blank"
              rel="noopener noreferrer"
              className="h-11">
              <img
                src="homeImg/googlestore.svg"
                alt="Get it on Google Play"
                className="h-full w-auto object-contain"
              />
            </a>

            <a
              href="#"
              target="_blank"
              rel="noopener noreferrer"
              className="h-11">
              <img
                src="homeImg/appstore.svg"
                alt="Available on the App Store"
                className="h-full w-auto object-contain"
              />
            </a>

            <a
              href="#"
              target="_blank"
              rel="noopener noreferrer"
              className="h-11">
              {/* Reset your h-50 class to use full-stretch proportions to align gracefully with neighbors */}
              <img
                src="homeImg/appGallary.svg"
                alt="Explore it on AppGallery"
                className="h-full w-auto object-contain"
              />
            </a>
          </motion.div>
        </div>

        {/* Right column (Illustration Artwork Mockup) */}
        <div className="w-full lg:w-auto flex justify-center max-w-sm sm:max-w-md lg:max-w-none">
          <img
            src="/smartBankingImg/mobileWallet.svg"
            alt="mobile wallet"
            // Replaced the static h-[700px] with responsive max-height rules so it scales elegantly down on small phones
            className="w-full h-auto max-h-[400px] sm:max-h-[500px] lg:max-h-[700px] object-contain"
          />
        </div>
      </div>
    </div>
  );
};

export default OrientalPayBanner;
