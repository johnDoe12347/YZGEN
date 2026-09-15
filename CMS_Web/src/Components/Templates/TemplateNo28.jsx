import React, { useState } from "react";
import { IoCall, IoMail, IoAdd, IoClose } from "react-icons/io5";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR, fadeUp } from "../../animation";

const faqFallback = [
  {
    question: "How do I open a Bank account?",
    answer: "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
  },
  {
    question: "How do I order a new card?",
    answer: "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
  },
];

const TemplateNo28 = ({ blockData = {} }) => {
  console.log(blockData, "data");
  const hasRealData =
    Array.isArray(blockData?.faqs) && blockData.faqs.length > 0;

  const displayItems = hasRealData
    ? blockData.faqs.map((block) => ({
        id: block.id,
        question: block.question || "Question Placeholder",
        answer: block.answer || "Answer Placeholder",
      }))
    : faqFallback;

  const [expandedIndex, setExpandedIndex] = useState(0);

  const toggleAccordion = (index) => {
    setExpandedIndex(expandedIndex === index ? null : index);
  };

  const contactPosts = blockData?.posts || [];
  // console.log(contactPosts, "contact post");

  return (
    <section className="py-12 md:pt-30 md:pb-0 text-[#1A1A1A] bg-nude ">
      <div className="cusContainer mx-auto px-4 sm:px-8 grid grid-cols-1 md:grid-cols-12 gap-10 md:gap-8 items-start">
        {/* Left Column: Contact Info */}
        <div className="md:col-span-5 flex flex-col space-y-8">
          <motion.h2
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="text-3xl md:text-4xl  font-bold tracking-tight"
            dangerouslySetInnerHTML={{
              __html: blockData?.category?.name || "Need help?",
            }}
          />

          <div className="space-y-6">
            {/* Phone Support */}
            <div className="flex items-center space-x-4">
              <motion.div
                variants={fadeUp(0.2)}
                initial="hidden"
                whileInView="show"
                viewport={{ once: true }}
                className="w-12 h-12 rounded-full bg-yellow-100 flex items-center justify-center text-black flex-shrink-0">
                {contactPosts[0]?.img ? (
                  <img
                    src={contactPosts[0].img}
                    alt="Phone Icon"
                    className="w-6 h-6 object-contain"
                  />
                ) : (
                  <IoCall className="text-xl text-red-600" />
                )}
              </motion.div>
              <div>
                <p
                  className="font-semibold text-base"
                  dangerouslySetInnerHTML={{
                    __html: contactPosts[0]?.title || " ",
                  }}
                />
                <p
                  className="text-xs text-gray-500 mt-0.5 dynamic-content"
                  dangerouslySetInnerHTML={{
                    __html: contactPosts[0]?.short_description || "",
                  }}
                />
              </div>
            </div>

            {/* Email Support */}
            <div className="flex items-center space-x-4">
              <motion.div
                variants={fadeUp(0.3)}
                initial="hidden"
                whileInView="show"
                viewport={{ once: true }}
                className="w-12 h-12 rounded-full bg-yellow-100 flex items-center justify-center text-black flex-shrink-0">
                {contactPosts[1]?.img ? (
                  <img
                    src={contactPosts[1].img}
                    alt="Email Icon"
                    className="w-6 h-6 object-contain"
                  />
                ) : (
                  <IoMail className="text-xl text-red-600" />
                )}
              </motion.div>
              <div>
                <p
                  className="font-semibold text-base"
                  dangerouslySetInnerHTML={{
                    __html: contactPosts[1]?.title || "",
                  }}
                />
                <p
                  className="text-xs text-gray-500 mt-0.5 dynamic-content"
                  dangerouslySetInnerHTML={{
                    __html: contactPosts[1]?.short_description || "",
                  }}
                />
              </div>
            </div>
          </div>
        </div>

        {/* Right Column: FAQ Accordion */}
        <div className="md:col-span-7 flex flex-col">
          <div className="divide-y divide-gray-200/80">
            {displayItems.map((item, index) => {
              const isExpanded = expandedIndex === index;
              return (
                <motion.div
                  variants={fadeInFR(0.1 * index)}
                  initial="hidden"
                  whileInView="show"
                  viewport={{ once: true }}
                  key={item.id || index}
                  className="py-5 first:pt-0 last:pb-0">
                  <button
                    onClick={() => toggleAccordion(index)}
                    className="w-full flex justify-between items-center text-left focus:outline-none group cursor-pointer">
                    <span
                      className="font-semibold text-base sm:text-lg pr-4 text-gray-900 group-hover:text-red-700 transition-colors"
                      dangerouslySetInnerHTML={{ __html: item.question }}
                    />
                    <span className="text-[#E04F37] flex-shrink-0 text-2xl font-light">
                      {isExpanded ? <IoClose /> : <IoAdd />}
                    </span>
                  </button>

                  <div
                    className={`grid transition-all duration-300 ease-in-out ${
                      isExpanded
                        ? "grid-rows-[1fr] opacity-100 mt-3"
                        : "grid-rows-[0fr] opacity-0"
                    }`}>
                    <div className="overflow-hidden">
                      <div
                        className="text-sm md:text-base text-gray-600 leading-relaxed dynamic-content pr-4"
                        dangerouslySetInnerHTML={{ __html: item.answer }}
                      />
                    </div>
                  </div>
                </motion.div>
              );
            })}
          </div>
        </div>
      </div>
    </section>
  );
};

export default TemplateNo28;
