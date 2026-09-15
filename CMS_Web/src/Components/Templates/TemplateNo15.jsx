import React from "react";
import { useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import RedButton from "../RedButton";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

export default function TemplateNo15({ blockData, blockDataArray }) {
  const navigate = useNavigate();
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  console.log(activeBlock, "csr");
  const postsData = activeBlock?.posts || [];
  const hasRealData = postsData.length > 0;
  const displayItems = hasRealData
    ? postsData.slice(0, 3).map((post) => ({
        id: post.id,
        category: activeBlock?.category?.name || "CSR ACTIVITIES",
        title: post.title || "Default Activity Title",
        date: post.created_at
          ? new Date(post.created_at).toLocaleDateString("en-US", {
              month: "short",
              day: "numeric",
              year: "numeric",
            })
          : "",
        image:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          "/defaultImg.jpg",
        slug: `/post-detail/${post.id}`,
        rawData: post,
      }))
    : [
        {
          id: 1,
          category: "CSR ACTIVITIES",
          slug: "/post-detail/1",
          image: "aboutImg/activityImg.png",
          date: "Sep 9, 2024",
          title:
            "COVID-19 ကာကွယ်ဆေးဝယ်ယူရရှိရေး ရန်ပုံငွေ အတွက် မြန်မာအရှေ့တိုင်းဘဏ်မှတစ်ဆင့် ငွေလွှဲဝန်ဆောင်ခ (အခမဲ့) ဖြင့် လှူဒါန်းနိုင်ပါပြီ",
          isBurmese: true,
        },
        {
          id: 2,
          category: "CSR ACTIVITIES",
          slug: "/post-detail/2",
          image: "aboutImg/activityImg1.png",
          date: "Sep 9, 2024",
          title: "Myanmar Traditional Htamanè Sticky Rice Festival",
          isBurmese: false,
        },
        {
          id: 3,
          category: "CSR ACTIVITIES",
          slug: "/post-detail/3",
          image: "aboutImg/activityImg2.png",
          date: "Sep 9, 2024",
          title: "Bago Children's Book Literature Festival",
          isBurmese: false,
        },
      ];

  // 3. Navigation handler passing the exact state payload
  const handleCardClick = (item) => {
    navigate(item.slug, { state: item.rawData });
  };

  // 4. View All Routing Logic extracted cleanly from root category elements
  const exploreMoreRoute =
    activeBlock?.category?.show_more_label &&
    activeBlock.category.show_more_label !== "-"
      ? activeBlock.category.show_more_label
      : "/";

  return (
    <div className="py-10 cusContainer mx-auto">
      <section
        className="w-full  px-4 py-8 rounded-3xl bg-white"
        style={{
          backgroundColor: activeBlock.bg_color || undefined,
        }}>
        {/* Header Section */}
        <div className="flex items-center justify-between border-b border-gray-300 pb-3 mb-8">
          {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-2xl font-bold tracking-wide text-gray-800"
          dangerouslySetInnerHTML={{
            __html: activeBlock?.category?.name || "CSR ACTIVITIES",
          }}
        /> */}
          <HeaderText
            text={activeBlock?.category?.name}
            className="uppercase "
          />
          {/* <button
            onClick={() => {
              navigate(exploreMoreRoute, {
                state: { allData: activeBlock },
              });
            }}
            className="flex items-center gap-1 text-sm md:text-base font-medium text-gray-600 hover:text-gray-900 transition-colors duration-200 cursor-pointer">
            View All
            <motion.svg
              variants={fadeUp(0.1)}
              initial="hidden"
              whileInView="show"
              xmlns="http://www.w3.org/2000/svg"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={1.5}
              stroke="currentColor"
              className="w-5 h-5 border border-gray-400 rounded-full p-0.5">
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M13.5 4.5L21 12m0 0l-7.5 7.5M21 12H3"
              />
            </motion.svg>
          </button> */}
        </div>

        {/* Grid Layout */}
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6">
          {displayItems.map((item, index) => (
            <motion.div
              variants={fadeUp(0.1 * index, item.id)}
              initial="hidden"
              whileInView="show"
              key={item.id}
              onClick={() => handleCardClick(item)}
              className="group cursor-pointer">
              {/* Image Container with Rounded Corners */}
              <div className="overflow-hidden rounded-xl bg-gray-100 aspect-[4/3] mb-4 shadow-sm border border-gray-100">
                <img
                  src={item.image}
                  alt=""
                  className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300 ease-in-out"
                  loading="lazy"
                />
              </div>

              {/* Meta Info */}
              <motion.div
                variants={fadeUp(0.2)}
                initial="hidden"
                whileInView="show"
                className="flex items-center gap-2 text-sm md:text-base lg:text-lg text-gray-500 mb-2 font-medium">
                <span dangerouslySetInnerHTML={{ __html: item.title }} />
                {/* <span className="text-gray-300">—</span> */}
              </motion.div>
              <time className="text-gray-400">{item.date}</time>

              {/* Title Block */}
              {/* <h3
              className="text-gray-800 font-semibold line-clamp-3 group-hover:text-blue-600 transition-colors duration-200 dynamic-content"
              dangerouslySetInnerHTML={{ __html: item.short_description }}
            /> */}
              <BodyText text={item.short_description} />
            </motion.div>
          ))}
        </div>
      </section>
      <div className="flex justify-start mt-4">
        <RedButton
          text="Explore More"
          className="px-8 py-3.5 text-xs md:text-sm tracking-widest "
          onClick={() => {
            navigate(exploreMoreRoute, {
              state: { allData: activeBlock },
            });
          }}
        />
      </div>
    </div>
  );
}
