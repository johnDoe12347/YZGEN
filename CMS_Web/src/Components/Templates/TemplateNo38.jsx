import React from "react";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";

// Standard icon and background design mapping schema matching your layout exactly
const baseStyles = [
  {
    bgColor: "bg-[#EAB308]",
    defaultTitle: "Send Money",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M12 19l9 2-9-18-9 18 9-2zm0 0v-8"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#EA580C]",
    defaultTitle: "Cash Out",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M17 9V7a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2m2 4h10a2 2 0 002-2v-6a2 2 0 00-2-2H9a2 2 0 00-2 2v6a2 2 0 002 2zm7-5a2 2 0 11-4 0 2 2 0 014 0z"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#005F73]",
    defaultTitle: "Make Payment",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-3 7h3m-3 4h3m-6-4h.01M9 16h.01"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#4F9D24]",
    defaultTitle: "Pay Bill",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16l3.5-2 3.5 2 3.5-2 3.5 2zM10 8h4m-4 4h4"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#0284C7]",
    defaultTitle: "Mobile Recharge",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <rect x="7" y="2" width="10" height="20" rx="2" ry="2" />
        <path strokeLinecap="round" strokeLinejoin="round" d="M12 18h.01" />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#311453]",
    defaultTitle: "Add Money",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path strokeLinecap="round" strokeLinejoin="round" d="M12 4v16m8-8H4" />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#7A0016]",
    defaultTitle: "Transfer Money",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#EC4899]",
    defaultTitle: "Insurance",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"
        />
      </svg>
    ),
  },
  {
    bgColor: "bg-[#0EA5E9]",
    defaultTitle: "Savings",
    icon: (
      <svg
        className="w-6 h-6 text-white"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
        />
      </svg>
    ),
  },
];

const TemplateNo38 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();
  // console.log(blockData, "template no 38");
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // 3. Map display items combining style design assets with custom database inputs
  const displayItems =
    postsData.length > 0
      ? postsData.map((post, i) => {
          const fallbackStyle = baseStyles[i % baseStyles.length];
          return {
            id: post.id,
            title: post.title,
            description: post.short_description || post.content,
            // bgColor: fallbackStyle.bgColor,
            // icon: fallbackStyle.icon,
            featuredImg:
              post.featured_desktop_image || post.featured_mobile_image,
            rawData: post,
          };
        })
      : baseStyles.map((style) => ({
          title: style.defaultTitle,
          description:
            "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
          bgColor: style.bgColor,
          icon: style.icon,
        }));

  return (
    <section className="bg-nude py-16 lg:py-30 px-4 md:px-8 lg:px-0">
      <div className="cusContainer mx-auto">
        {/* Main Section Header */}
        <HeaderText
          text={activeBlock?.category?.name || "Products & Services"}
          className="text-center mb-10"
        />
        {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-3xl md:text-4xl font-bold text-center text-[#1E293B] mb-16 tracking-tight"
          dangerouslySetInnerHTML={{
            __html: activeBlock?.category?.name || "Products & Services",
          }}
        /> */}

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-y-12 gap-x-8 relative">
          {displayItems.map((service, index) => (
            <motion.div
              variants={fadeUp(0.1 * index, service.id)}
              initial="hidden"
              whileInView="show"
              key={service.id || index}
              // onClick={() => {
              //   if (service.rawData) {
              //     navigate(`/post-detail/${service.id}`, {
              //       state: service.rawData,
              //     });
              //   }
              // }}
              className={`relative flex items-start space-x-4 text-left`}>
              {/* Colored Icon Badge */}
              <div
                className={` rounded-xl flex items-center justify-center flex-shrink-0  transition-transform duration-200 hover:scale-105`}>
                {service.featuredImg ? (
                  <img src={service.featuredImg} alt="" className="" />
                ) : (
                  service.icon
                )}
              </div>

              {/* Text Content Block */}
              <div className="space-y-1">
                <h3
                  className="font-bold text-[#1E293B] text-lg"
                  dangerouslySetInnerHTML={{ __html: service.title }}
                />
                <p
                  className="text-base text-gray-500 leading-relaxed  dynamic-content"
                  dangerouslySetInnerHTML={{ __html: service.description }}
                />
              </div>

              {index < 6 && (
                <div className="hidden lg:block absolute -bottom-6 left-0 right-0 border-b border-dashed border-gray-300/60" />
              )}
            </motion.div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default TemplateNo38;
