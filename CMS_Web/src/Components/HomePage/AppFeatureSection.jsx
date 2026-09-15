import React, { useState, useEffect } from "react";
import { FaChevronDown } from "react-icons/fa6";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { useTemplateApi4 } from "../../Hooks/useTemplateApi4";

export default function AppFeatureSection() {
  const { data: template4Data, isLoading, error } = useTemplateApi4(4);

  // Safely grab the rules array based on the structure you provided
  const rulesArray = template4Data?.data[0]?.loan_calculator_rules || [];

  // Form states matching your UI labels
  const [service, setService] = useState("");
  const [agentPoint, setAgentPoint] = useState("250"); // Keeping your default clean values
  const [charge, setCharge] = useState("10");
  // Sync state once asynchronous data loads
  useEffect(() => {
    if (rulesArray.length > 0) {
      setService(rulesArray[0]?.rule_type || "");
    }
  }, [template4Data]);

  const handleCalculate = (e) => {
    e.preventDefault();
    // console.log("Calculating values:", { service, agentPoint, charge });
  };
  if (isLoading) return <div>Loading layout...</div>;
  if (error) return <div>Error loading data...</div>;
  if (!template4Data?.data) return null;

  const categoryName = template4Data?.data[0].category.name;

  return (
    <motion.section className="bg-nude min-h-[600px] py-16 md:py-24 relative overflow-hidden">
      <div className="bg-[url('homeImg/Group.svg')] cusContainer mx-auto px-4 lg:px-0 relative z-10">
        <div className="grid grid-cols-1 lg:grid-cols-12 items-center">
          {/* Left Column: App Promo Content */}
          <div className="lg:col-span-6 space-y-8">
            <div className="space-y-4">
              <motion.h2
                variants={fadeUp(0.5)}
                initial="hidden"
                whileInView="show"
                className="text-4xl md:text-5xl font-extrabold text-dark-red leading-tight tracking-tight">
                {template4Data?.data[0].title}
              </motion.h2>
              <motion.p
                variants={fadeUp(0.6)}
                initial="hidden"
                whileInView="show"
                className="text-sm md:text-base text-stone-600 max-w-lg leading-relaxed font-medium">
                {template4Data?.data[0].short_description}
              </motion.p>
            </div>

            {/* App Mockups Container */}
            <motion.div
              variants={fadeInFL(0.5)}
              initial="hidden"
              whileInView="show"
              className="flex items-end gap-4 pt-4">
              <img
                src={
                  template4Data?.data[0].featured_desktop_image_left
                    ? template4Data?.data[0].featured_desktop_image_left
                    : "homeImg/mobile.png"
                }
                alt="mobile image"
              />
            </motion.div>

            {/* Store Download Badges */}
            <motion.div
              variants={fadeUp(0.5)}
              initial="hidden"
              whileInView="show"
              className="flex flex-wrap gap-3 pt-4">
              <a href="#playstore" className="">
                <img
                  src="homeImg/googlestore.svg"
                  alt="Get it on Google Play"
                />
              </a>
              <a href="#appstore" className="">
                <img
                  src="homeImg/appstore.svg"
                  alt="Available on the App Store"
                />
              </a>
            </motion.div>
          </div>

          {/* Right Column */}
          <div className="lg:col-span-6 relative w-full flex flex-col md:flex-row items-center justify-center min-h-[420px] pt-12 md:pt-0">
            <motion.div
              variants={fadeInFL(0.6)}
              initial="hidden"
              whileInView="show"
              className="w-full pr-40 rounded-xl overflow-hidden ">
              <img
                src={
                  template4Data?.data[0].featured_desktop_image_right
                    ? template4Data?.data[0].featured_desktop_image_right
                    : "homeImg/manImg.png"
                }
                alt="Smiling man holding debit card using digital device"
                className="w-full h-[320px] md:h-[380px] object-cover"
              />
            </motion.div>

            {/* My Calculator */}
            <motion.div
              variants={fadeInFR(0.5)}
              initial="hidden"
              whileInView="show"
              className="w-full md:w-[280px] lg:w-[320px] bg-dark-red text-white p-6 shadow-2xl rounded-sm mt-6 md:mt-0 md:absolute md:bottom-[-20px] md:right-0 z-20 border border-[#520014]">
              <h3 className="text-xl font-bold tracking-tight mb-6">
                {categoryName}
              </h3>
              <form onSubmit={handleCalculate} className="space-y-4">
                {/* Field 1: Services Select UI */}
                <div className="bg-white rounded px-3 py-1.5 relative group cursor-pointer">
                  <label className="block text-[10px] font-bold text-gray-400 uppercase tracking-wide">
                    Services
                  </label>
                  <div className="flex items-center justify-between text-gray-800 font-bold text-xs mt-0.5">
                    <span>{service || "Select Dynamic Service"}</span>
                    <FaChevronDown className="text-[10px] text-gray-500" />
                  </div>

                  {/* Invisible native select that updates state cleanly */}
                  <select
                    value={service}
                    onChange={(e) => setService(e.target.value)}
                    className="absolute text-black inset-0 opacity-0 cursor-pointer w-full h-full">
                    {rulesArray.map((rule, idx) => (
                      <option key={idx} value={rule.rule_type}>
                        {rule.rule_type}
                      </option>
                    ))}
                  </select>
                </div>

                {/* Field 2: Agent Point Amount UI */}
                <div className="bg-white rounded px-3 py-1.5 relative group cursor-pointer">
                  <label className="block text-[10px] font-bold text-gray-400 uppercase tracking-wide">
                    Agent Point Amount:
                  </label>
                  <div className="flex items-center justify-between text-gray-800 font-bold text-sm mt-0.5">
                    <span>{agentPoint}</span>
                    <FaChevronDown className="text-[10px] text-gray-500" />
                  </div>
                  <select
                    value={agentPoint}
                    onChange={(e) => setAgentPoint(e.target.value)}
                    className="absolute inset-0 opacity-0 cursor-pointer w-full h-full">
                    {/* Placeholder values for selection if not explicitly returned in root level */}
                    <option value="100">100</option>
                    <option value="250">250</option>
                    <option value="500">500</option>
                    <option value="1000">1000</option>
                  </select>
                </div>

                {/* Field 3: Charge UI */}
                <div className="bg-white rounded px-3 py-1.5 relative group cursor-pointer">
                  <label className="block text-[10px] font-bold text-gray-400 uppercase tracking-wide">
                    Charge
                  </label>
                  <div className="flex items-center justify-between text-gray-800 font-bold text-sm mt-0.5">
                    <span>{charge}</span>
                    <FaChevronDown className="text-[10px] text-gray-500" />
                  </div>
                  <select
                    value={charge}
                    onChange={(e) => setCharge(e.target.value)}
                    className="absolute inset-0 opacity-0 cursor-pointer w-full h-full">
                    <option value="5">5</option>
                    <option value="10">10</option>
                    <option value="15">15</option>
                    <option value="20">20</option>
                  </select>
                </div>

                {/* Action Trigger Submit Button */}
                <button
                  type="submit"
                  className="w-full bg-yellow-100 hover:bg-[#e2b722] text-stone-900 text-xs font-extrabold tracking-wider py-3.5 rounded transition-colors uppercase mt-2 shadow-md">
                  Calculate
                </button>
              </form>
            </motion.div>
          </div>
        </div>
      </div>
    </motion.section>
  );
}
