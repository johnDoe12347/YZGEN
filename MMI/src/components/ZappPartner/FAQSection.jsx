import { useState } from "react";
import { ChevronDown, ChevronUp } from "lucide-react";
import { div } from "framer-motion/client";
import { motion } from "framer-motion";
import { fadeUp } from "../../animations";
export default function FAQSection({ title, faqData }) {
  const [openIndex, setOpenIndex] = useState(0);

  const toggle = (index) => {
    setOpenIndex(openIndex === index ? null : index);
  };

  return (
    <div className=" bg-[url('/ZappPartnerImg/FAQSectionBg.png')] bg-center bg-cover overflow-auto">
      <div className="max-w-3xl mx-auto px-4  lg:pt-20 py-10">
        {/* Title */}
        <h2 className="text-white text-center text-3xl font-bold mb-10">
          {title}
        </h2>

        {/* FAQ List */}
        <div className="xl:space-y-10 space-y-4">
          {faqData.map((item, index) => (
            <motion.div
              variants={fadeUp(0.2 * index)}
              initial="hidden"
              whileInView="show"
              key={index}
              className="bg-gray-100 rounded shadow">
              {/* Question */}
              <button
                onClick={() => toggle(index)}
                className="w-full flex justify-between items-center p-4 text-left font-semibold">
                {item.Title}
                {openIndex === index ? (
                  <div className=" border border-black rounded-full p-2 cursor-pointer">
                    <ChevronUp size={20} />
                  </div>
                ) : (
                  <div className=" border border-black rounded-full p-2 cursor-pointer">
                    <ChevronDown size={20} />
                  </div>
                )}
              </button>

              {/* Answer */}
              {openIndex === index && (
                <div className="px-4 pb-4 text-gray-600 text-sm leading-relaxed">
                  {item.Text}
                </div>
              )}
            </motion.div>
          ))}
        </div>
      </div>
    </div>
  );
}
