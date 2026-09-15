import React, { useState, useMemo, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo30 = ({ blockData }) => {
  const navigate = useNavigate();
  const { categorySlug } = useParams();

  // 1. Bind data directly from the component props instead of location.state
  const activeBlock = blockData || null;
  const itemsSource = activeBlock?.posts || [];

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 9;

  if (itemsSource.length === 0) {
    return (
      <div className="text-center py-20">
        <h2 className="text-xl font-bold text-gray-700">
          No data found for {categorySlug || "this section"}
        </h2>
        <button
          onClick={() => navigate("/")}
          className="mt-4 text-blue-500 underline">
          Go Back Home
        </button>
      </div>
    );
  }
  // const category_description= activeBlock?.category?.short_description,
  // 2. Format loop items dynamically from the prop source array
  const formattedItems = useMemo(() => {
    return itemsSource.map((block) => ({
      id: block.id,
      category: activeBlock?.category?.name,
      title: block.title, //post title
      short_description: block.short_description, //post short description
      image:
        block.featured_desktop_image ||
        block.featured_desktop_image_left ||
        "/defaultImg.jpg",
      slug: `/post-detail/${block.id}`,
      rawData: block,
    }));
  }, [itemsSource, activeBlock]);

  // 3. Handle Pagination slicing
  const totalPages = Math.ceil(formattedItems.length / itemsPerPage);
  const currentItems = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return formattedItems.slice(start, start + itemsPerPage);
  }, [formattedItems, currentPage, itemsPerPage]);

  const handleCardClick = (item) => {
    navigate(item.slug, { state: item.rawData });
  };
  useEffect(() => {
    window.scrollTo({
      top: 20,
      behavior: "smooth",
    });
  }, [currentPage]);

  return (
    <section className="bg-nude px-4  pt-10">
      <div className="cusContainer mx-auto text-center ">
        <HeaderText text={activeBlock?.title} className="mb-8" />
        {/* <BodyText
          text={activeBlock?.category?.short_description}
          className="text-center"
        /> */}
        {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-3xl font-extrabold text-gray-900 mb-3"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.category?.name ||
              activeBlock?.title ||
              "Announcements",
          }}
        /> */}
        {/* <motion.p
          variants={fadeUp(0.2)}
          initial="hidden"
          whileInView="show"
          className="text-sm md:text-base text-gray-600 mb-12 max-w-2xl mx-auto font-medium dynamic-content"
          dangerouslySetInnerHTML={{
            __html: activeBlock?.category?.short_description,
          }}></motion.p> */}

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-8 mb-12">
          {currentItems.map((item, index) => (
            <motion.div
              variants={fadeUp(0.1 * index, item.id)}
              initial="hidden"
              whileInView="show"
              key={item.id}
              onClick={() => handleCardClick(item)}
              className="relative group h-[400px]  w-full overflow-hidden rounded-3xl shadow-md cursor-pointer">
              <img
                src={item.image}
                alt="Preview"
                className="absolute inset-0 w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
              />
              <div className="absolute bottom-0 left-0 right-0 h-1/2 bg-gradient-to-t from-dark-red/60 to-transparent pointer-events-none" />
              <div className="absolute bottom-0 left-0 right-0 p-5 text-left">
                <span
                  className="text-xs font-semibold text-gray-300 uppercase tracking-widest block mb-1"
                  dangerouslySetInnerHTML={{ __html: item.category }}></span>
                <div
                  className="text-white font-bold text-sm md:text-base mb-4 line-clamp-2 dynamic-content"
                  dangerouslySetInnerHTML={{ __html: item.title }}
                />
                <div>
                  <RedButton
                    text="Read More"
                    className="py-1.5 px-3.5 text-sm border-dark-red"
                    onClick={(e) => {
                      e.stopPropagation(); // Prevents the card wrapper handler from firing a second time
                      handleCardClick(item);
                    }}
                  />
                </div>
              </div>
            </motion.div>
          ))}
        </div>

        {/* Pagination Rendering Controls */}
        {totalPages > 1 && (
          <div className="flex items-center justify-center gap-2 mt-12">
            <button
              disabled={currentPage === 1}
              onClick={() => setCurrentPage((p) => p - 1)}
              className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
              Previous
            </button>

            {Array.from({ length: totalPages }, (_, i) => (
              <button
                key={i}
                onClick={() => setCurrentPage(i + 1)}
                className={`w-8 h-8 text-sm  font-bold rounded-full  ${
                  currentPage === i + 1
                    ? "bg-dark-red text-white"
                    : "border bg-white"
                }`}>
                {i + 1}
              </button>
            ))}

            <button
              disabled={currentPage === totalPages}
              onClick={() => setCurrentPage((p) => p + 1)} // Fixed: changed from p - 1 to p + 1
              className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
              Next
            </button>
          </div>
        )}
      </div>
    </section>
  );
};

export default TemplateNo30;
