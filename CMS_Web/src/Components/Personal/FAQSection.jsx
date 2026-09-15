import React, { useState } from "react";
import { IoCall, IoMail, IoAdd, IoClose } from "react-icons/io5";
import { HiArrowNarrowRight } from "react-icons/hi";

const FAQSection = () => {
  const [expandedIndex, setExpandedIndex] = useState(3);

  const faqData = [
    {
      question: "How do I open an Bank account?",
      answer:
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    },
    {
      question: "How do I order a new card?",
      answer:
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    },
    {
      question: "How to change my account limits?",
      answer:
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    },
    {
      question: "How does Banko premium works?",
      answer:
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Dui accumsan sit amet nulla facilisi morbi. Eget gravida cum sociis natoque penatibus et magnis dis parturient.",
    },
    {
      question: "Can I have two Banko accounts?",
      answer:
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    },
  ];

  const toggleAccordion = (index) => {
    setExpandedIndex(expandedIndex === index ? null : index);
  };

  return (
    <div className="   s flex items-center justify-center lg:pt-10 pt-0  text-[#1A1A1A]">
      <div className=" cusContainer mx-auto w-full grid grid-cols-1 md:grid-cols-12 gap-12 md:gap-8">
        {/* Left Column: Contact Info */}
        <div className="md:col-span-5 flex flex-col justify-start space-y-8">
          <h2 className="text-3xl md:text-5xl font-bold tracking-tight">
            Need help?
          </h2>

          <div className="space-y-6">
            {/* Phone Support */}
            <div className="flex items-center space-x-4">
              <div className="w-12 h-12 rounded-full bg-yellow-100 flex items-center justify-center text-black">
                <IoCall className="text-xl text-red-100" />
              </div>
              <div>
                <p className="font-semibold text-base">+49 176 123 456</p>
                <p className="text-xs text-gray-500 mt-0.5">Support Hotline</p>
              </div>
            </div>

            {/* Email Support */}
            <div className="flex items-center space-x-4">
              <div className="w-12 h-12 rounded-full bg-yellow-100 flex items-center justify-center text-black">
                <IoMail className="text-xl text-red-100" />
              </div>
              <div>
                <p className="font-semibold text-base">help@banquee.com</p>
                <p className="text-xs text-gray-500 mt-0.5">Support Email</p>
              </div>
            </div>
          </div>

          {/* Support Link */}
          <a
            href="#support"
            className="inline-flex items-center space-x-2 text-[#E04F37] font-semibold hover:underline group w-fit pt-2">
            <span>Support</span>
            <HiArrowNarrowRight className="text-lg transform group-hover:translate-x-1 transition-transform" />
          </a>
        </div>

        {/* Right Column: FAQ Accordion */}
        <div className="md:col-span-7 flex flex-col justify-start">
          <div className="divide-y divide-gray-200/60">
            {faqData.map((item, index) => {
              const isExpanded = expandedIndex === index;
              return (
                <div key={index} className="py-5 first:pt-0 last:pb-0">
                  <button
                    onClick={() => toggleAccordion(index)}
                    className="w-full flex justify-between items-center text-left focus:outline-none">
                    <span className="font-semibold text-[15px] sm:text-base pr-4">
                      {item.question}
                    </span>
                    <span className="text-[#E04F37] flex-shrink-0 text-2xl font-light">
                      {isExpanded ? <IoClose /> : <IoAdd />}
                    </span>
                  </button>

                  {/* Smooth height transition wrapper */}
                  <div
                    className={`grid transition-all duration-300 ease-in-out ${
                      isExpanded
                        ? "grid-rows-[1fr] opacity-100 mt-3"
                        : "grid-rows-[0fr] opacity-0"
                    }`}>
                    <div className="overflow-hidden">
                      <p className="text-xs sm:text-sm text-gray-500 leading-relaxed max-w-[92%]">
                        {item.answer}
                      </p>
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
};

export default FAQSection;
