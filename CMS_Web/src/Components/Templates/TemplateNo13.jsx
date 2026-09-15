import React from "react";
import { useNavigate } from "react-router-dom";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const announcements = [
  {
    id: 1,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement.png",
  },
  {
    id: 2,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement1.png",
  },
  {
    id: 3,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement2.png",
  },
];

const TemplateNo13 = ({ blockData, blockDataArray }) => {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  const postsData = activeBlock?.posts || [];
  const hasRealData = postsData.length > 0;

  // Map the display items strictly from the nested posts schema
  const displayItems = hasRealData
    ? postsData.slice(-3).map((post) => ({
        id: post.id,
        category: activeBlock?.title || "Announcements",
        title: post.title,
        description: post.short_description,
        image:
          post.featured_desktop_image ||
          post.featured_mobile_image ||
          "/public/defaultImg.jpg",
        slug: `/post-detail/${post.id}`,
        rawData: post,
      }))
    : announcements;

  const navigate = useNavigate();

  const handleCardClick = (item) => {
    navigate(item.slug, { state: item.rawData });
  };
  // Extract navigation configurations cleanly from the root parent layout element
  const exploreMoreRoute =
    activeBlock?.category?.show_more_label &&
    activeBlock.category.show_more_label !== "-"
      ? activeBlock.category.show_more_label
      : "/";

  return (
    <section className="bg-nude py-5 px-4">
      <div className="cusContainer mx-auto text-center">
        {/* Header Elements */}
        {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-3xl font-extrabold text-gray-900 mb-3 tracking-tight"
          dangerouslySetInnerHTML={{
            __html: activeBlock?.category?.name || "Announcements",
          }}
        /> */}
        <HeaderText text={activeBlock?.category?.name} className="uppercase " />
        <BodyText
          text={activeBlock?.category?.short_description}
          className="text-sm md:text-base lg:text-lg text-gray-600 mb-12 max-w-2xl mx-auto font-medium dynamic-content"
        />
        {/* <motion.p
          variants={fadeUp(0.3)}
          initial="hidden"
          whileInView="show"
          className="text-sm md:text-base lg:text-lg text-gray-600 mb-12 max-w-2xl mx-auto font-medium dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.category?.short_description ||
              "Explore our latest activities, news, and blog articles to stay informed and connected.",
          }}
        /> */}

        {/* Dynamic Card Grid Layout */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-10 ">
          {displayItems.map((item, index) => (
            <motion.div
              variants={fadeUp(0.1 * index, item.id)}
              initial="hidden"
              whileInView="show"
              key={item.id}
              className="relative group 2xl:h-[500px] xl:h-[420px] h-[350px] w-full overflow-hidden rounded-3xl shadow-md cursor-pointer"
              onClick={() => handleCardClick(item)}>
              {/* Card Image Cover background */}
              <img
                src={item.image}
                alt=""
                className="absolute inset-0 w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
              />

              {/* Dark Linear Gradient Overlay for text readability */}
              <div className="absolute inset-0 bg-gradient-to-t from-black/90 via-black/40 to-transparent" />

              {/* Text Context Content Block */}
              <div className="absolute bottom-0 left-0 right-0 p-5 text-left flex flex-col justify-end backdrop-blur-[3px] ">
                <motion.span
                  variants={fadeInFL(0.3)}
                  initial="hidden"
                  whileInView="show"
                  className=" font-medium text-gray-300 uppercase tracking-wider mb-2"
                  dangerouslySetInnerHTML={{ __html: item.category }}
                />

                {/* Post Title Wrapper */}
                <motion.div
                  variants={fadeInFL(0.4)}
                  initial="hidden"
                  whileInView="show"
                  className="text-white font-bold text-base md:text-lg leading-snug mb-1 line-clamp-2 html-title-container"
                  dangerouslySetInnerHTML={{ __html: item.title }}
                />

                {/* Post Short Content Snippet Wrapper */}
                <motion.div
                  variants={fadeInFL(0.5)}
                  initial="hidden"
                  whileInView="show"
                  className="text-gray-300 text-sm md:text-base  leading-relaxed mb-4 line-clamp-2 html-description-container dynamic-content"
                  dangerouslySetInnerHTML={{ __html: item.description }}
                />
                <motion.div
                  variants={fadeInFL(0.6)}
                  initial="hidden"
                  whileInView="show"
                  className="text-gray-300 text-sm md:text-base leading-relaxed mb-4 line-clamp-2 html-description-container dynamic-content"
                  dangerouslySetInnerHTML={{ __html: item.content }}
                />

                {/* Embedded individual RedButton */}
                <div>
                  <RedButton
                    text="Read More"
                    className="py-2 px-4 text-sm border-dark-red "
                    onClick={(e) => {
                      e.stopPropagation();
                      handleCardClick(item);
                    }}
                  />
                </div>
              </div>
            </motion.div>
          ))}
        </div>

        {/* Section Footer Trigger */}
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
    </section>
  );
};

export default TemplateNo13;
