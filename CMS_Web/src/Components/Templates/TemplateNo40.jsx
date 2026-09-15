import React from "react";
import { useNavigate } from "react-router-dom";
import { IoCheckmarkCircle } from "react-icons/io5";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

// Hardcoded fallback data array layout to maintain design preview stability if the posts feed is empty
const defaultTransactions = [
  {
    id: 1,
    type: "Transfer to Own Bank",
    account: "*** *** *** 1234",
    amount: "50,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
  {
    id: 2,
    type: "Transfer to Other Bank",
    account: "•••• •••• •••• 1234",
    amount: "150,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
  {
    id: 3,
    type: "Bill Payment",
    account: "•••• •••• •••• 1234",
    amount: "20,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
  {
    id: 4,
    type: "Mobile Top Up",
    account: "•••• •••• •••• 1234",
    amount: "10,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
  {
    id: 5,
    type: "Transfer to Other Bank",
    account: "•••• •••• •••• 1234",
    amount: "50,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
  {
    id: 6,
    type: "Bank Deposit",
    account: "•••• •••• •••• 1234",
    amount: "50,000.00 Ks",
    date: "31-Jan-2026",
    icon: "/smartBankingImg/logoBadge.svg",
  },
];

const fallbackFeatures = ["Malesuada Ipsum", "Vestibulum", "Parturient Lorem"];

const TemplateNo40 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();
  // console.log(blockData, "template 40");
  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  console.log(activeBlock, "tempalte 40");
  const postsData = activeBlock?.posts || [];
  const displayTransactions =
    postsData.length > 0
      ? postsData.map((post, i) => ({
        id: post.id,
        type: post.title,
        account: post.short_description || "",
        amount: post.content || "0.00 Ks",
        date: post.created_at
          ? post.content.replace(/<[^>]*>/g, "")
          : "31-Jan-2026", // strips html tags if present
        icon:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          "/smartBankingImg/logoBadge.svg",
        rawData: post,
      }))
      : defaultTransactions;

  return (
    <div className="bg-dark-red lg:p-12 p-8">
      <div className="cusContainer mx-auto flex flex-col md:flex-row items-center gap-5 2xl:h-[700px] xl:h-[600px] justify-center md:justify-between  overflow-hidden">
        {/* LEFT: Text Content & Presentation Features */}
        <div className="flex flex-col md:w-[600px] 2xl:w-2/3 text-white text-left">
          {/* <motion.h2
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-3xl md:text-4xl font-bold tracking-tight mb-4 leading-[1.15]"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.category?.name,
            }}
          />
          <motion.p
            variants={fadeInFL(0.2)}
            initial="hidden"
            whileInView="show"
            className="text-amber-100/70 text-lg leading-relaxed mb-6 font-light dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.content ||
                "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do <br class='hidden md:inline' /> eiusmod tempor incididunt ut labore et.",
            }}
          /> */}
          <HeaderText text={activeBlock?.category?.name} className="text-white" />
          <BodyText text={activeBlock?.content} className="text-white" />
          <BodyText text={activeBlock?.short_description} className="text-white" />
          {/* <motion.p
            variants={fadeInFL(0.3)}
            initial="hidden"
            whileInView="show"
            className="text-amber-100/70 text-lg leading-relaxed mb-6 font-light dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                activeBlock?.short_description ||
                "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do <br class='hidden md:inline' /> eiusmod tempor incididunt ut labore et.",
            }}
          /> */}
        </div>

        {/* RIGHT: Transaction Feed Stack Container */}
        <div className="lg:max-w-[380px] max-w-[300px] max-h-[520px]">
          <img
            src={
              activeBlock?.featured_desktop_image_left ||
              activeBlock?.featured_desktop_image_right
            }
            className="w-full h-full"
          />
        </div>
        {/* <div className="w-full lg:max-w-[380px] max-w-[300px] flex flex-col gap-3.5 max-h-[520px] overflow-y-auto pr-1 custom-scrollbar">
          {displayTransactions.map((tx, idx) => (
            <motion.div
              variants={fadeIn(0.1 * idx, tx.id)}
              initial="hidden"
              whileInView="show"
              key={tx.id || idx}
              className={`w-full bg-white rounded-xl p-3.5 flex items-center justify-between shadow-md border border-white/5 transform transition duration-200 hover:scale-[1.01] `}>
              <div className="flex items-center gap-3.5 text-left">
                <img
                  src={tx.icon}
                  alt=""
                  className="w-10 h-10 object-contain flex-shrink-0"
                />
                <div className="flex flex-col">
                  <span
                    className="text-sm font-bold text-[#1a1412] tracking-tight"
                    dangerouslySetInnerHTML={{ __html: tx.type }}
                  />
                  <span
                    className="text-sm text-gray-400 font-medium tracking-wider mt-0.5"
                    dangerouslySetInnerHTML={{ __html: tx.account }}
                  />
                </div>
              </div>
              <div className="flex flex-col items-end text-right">
                <span
                  className="text-sm font-bold text-[#b52a32] tracking-tight"
                  dangerouslySetInnerHTML={{ __html: tx.amount }}
                />
                <span
                  className="text-xs text-gray-400 font-medium mt-1"
                  dangerouslySetInnerHTML={{ __html: tx.date }}
                />
              </div>
            </motion.div>
          ))}
        </div> */}
      </div>
    </div>
  );
};

export default TemplateNo40;
