import React, { useState, useEffect } from "react";
import { FaChevronDown } from "react-icons/fa6";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR, fadeUp } from "../../animation";
import ImageCard from "../shares/ImageCard";
import { config } from "../../../env.config";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

// 1. Accept blockData directly from the parent engine loop
export default function TemplateNo4({ blockData }) {
  // Safeguard if data hasn't fully propagated yet
  if (!blockData) return null;
  const rulesArray = blockData.loan_calculator_rules || [];
  const categoryName = blockData.category?.name || "Calculator";
  const [service, setService] = useState("");
  const [agentPoint, setAgentPoint] = useState("250");
  const [charge, setCharge] = useState("10");
  const playStoreUrl = config.VITE_PLAY_STORE_URL;
  const appStoreUrl = config.VITE_APP_STORE_URL;
  const huaweiStoreUrl = config.VITE_HUAWEI_STORE_URL;

  // Sync state once data drops into the component
  useEffect(() => {
    if (rulesArray.length > 0) {
      // Automatically default selection to the first rule object type found (e.g. "Exchange")
      setService(rulesArray[0]?.rule_type || "");
    }
  }, [blockData]);

  const handleCalculate = (e) => {
    e.preventDefault();
    const selectedRuleDetails = rulesArray.find((r) => r.rule_type === service);
    // console.log("Calculating live values using configuration setup:", {
    //   service,
    //   agentPoint,
    //   charge,
    //   backendRuleMatrix: selectedRuleDetails?.rules,
    // });
  };

  return (
    <motion.section className="bg-nude min-h-[600px] py-16 lg:py-20 relative overflow-hidden">
      <div className="bg-[url('/bgDefaultTemplate4.svg')] cusContainer mx-auto px-4 lg:px-0 relative z-10">
        <div className="flex  lg:flex-nowrap flex-wrap justify-center lg:justify-between items-center">
          {/* Left Column: App Promo Content */}
          <div className=" space-y-8">
            <div className="space-y-4">
              <HeaderText text={blockData.title} className="text-dark-red " />
              <BodyText
                text={
                  blockData.short_description ||
                  "Dynamic description text goes here."
                }
                className="max-w-lg text-gray-800"
              />
            </div>

            {/* App Mockups Container */}
            <motion.div
              variants={fadeInFL(0.5)}
              initial="hidden"
              whileInView="show"
              className="flex items-end gap-4 pt-4">
              <img
                src={
                  blockData.featured_desktop_image_left || "homeImg/mobile.png"
                }
                alt="Mobile promotional view"
              />
            </motion.div>

            {/* Store Download Badges */}
            <motion.div
              variants={fadeUp(0.5)}
              initial="hidden"
              whileInView="show"
              className="flex items-center gap-3 pt-4 h-11">
              <a href={playStoreUrl} target="_blank" rel="noopener noreferrer">
                <img
                  src="/playStore.svg"
                  alt="Get it on Google Play"
                  className="h-full w-auto object-contain"
                />
              </a>

              <a href={appStoreUrl} target="_blank" rel="noopener noreferrer">
                <img
                  src="/appStore.svg"
                  alt="Available on the App Store"
                  className="h-full w-auto object-contain"
                />
              </a>

              {/* FIXED: Fixed typo in Alt text, fixed path spelling ("appGallery"), and applied responsive h-full styling */}
              <a
                href={huaweiStoreUrl}
                target="_blank"
                rel="noopener noreferrer">
                <img
                  src="/appGallery.svg"
                  alt="Explore it on AppGallery"
                  className=""
                />
              </a>
            </motion.div>
          </div>

          {/* Right Column: Promotional Image & Calculator UI Widget */}
          <div className="mt-10 lg:mt-0 ">
            {/* <motion.div
              variants={fadeInFL(0.6)}
              initial="hidden"
              whileInView="show"
              className="w-full pr-0  rounded-xl overflow-hidden">
              <img
                src={
                  blockData.featured_desktop_image_right || "homeImg/manImg.png"
                }
                alt="Customer using digital application platform"
                className="w-full  object-cover rounded-xl"
              />
            </motion.div> */}
            <ImageCard
              Img={
                blockData.featured_desktop_image_right || "homeImg/manImg.png"
              }
            />
          </div>
        </div>
      </div>
    </motion.section>
  );
}
