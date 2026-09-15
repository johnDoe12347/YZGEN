import React, { useState, useMemo, useEffect } from "react";
import { useLocation, useParams, useNavigate } from "react-router-dom";
import RedButton from "../Components/RedButton";
import Hero from "../Components/HomePage/News/Hero";
import { apiClient } from "../api/apiClient";
import Loading from "../Loading";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL } from "../animation";
import ImageCard from "../Components/shares/ImageCard";

const CategoryGridPage = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const { categorySlug } = useParams();

  // 1. Initial Local States
  const [fetchedData, setFetchedData] = useState(null);
  const [isLoading, setIsLoading] = useState(!location.state?.allData);
  const [fetchError, setFetchError] = useState(null);
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 9;

  // 2. Fetch data fallback if route was accessed via direct link/refresh
  useEffect(() => {
    // If router state exists, do not trigger API call
    if (location.state?.allData) {
      setFetchedData(location.state.allData);
      setIsLoading(false);
      return;
    }
    const fetchPageBySlug = async () => {
      try {
        setIsLoading(true);
        setFetchError(null);

        // Map your path slugs cleanly to their exact API endpoint parameters
        let menuItemId = 197; // Default Latest News / Announcement item ID
        let categoryId = 13; // Default Category ID

        if (categorySlug === "promotion") {
          categoryId = 14; // Kept as 13 if it shares the same parent category block context
        }

        const response = await apiClient.get(
          `/page/menu_item_id/${menuItemId}/category_id/${categoryId}`,
          { params: { lng: "en" } },
        );

        // Check if response is successful and contains array items
        if (
          response.data?.success &&
          Array.isArray(response.data?.data) &&
          response.data.data.length > 0
        ) {
          // Extract the main page layout block from the first element of the array
          const pageBlock = response.data.data[0];
          console.log(pageBlock, "page block");

          setFetchedData({
            category: {
              name:
                pageBlock?.title ||
                (categorySlug === "announcement"
                  ? "Announcement"
                  : "Promotion"),
            },
            title: pageBlock?.title,
            short_description: pageBlock?.short_description,
            featured_desktop_image_left: pageBlock?.featured_desktop_image_left,
            posts: pageBlock?.posts || [],
          });
        } else {
          throw new Error("Invalid payload data returned from network.");
        }
      } catch (err) {
        console.error("Failed to load category list data:", err);
        setFetchError(err.message || "Something went wrong.");
      } finally {
        setIsLoading(false);
      }
    };

    fetchPageBySlug();
  }, [categorySlug, location.state]);

  useEffect(() => {
    window.scrollTo({
      top: 20,
      behavior: "smooth",
    });
  }, [currentPage]);

  // 3. Derived Variables (Uses state data or fetched fallback data smoothly)
  const activeBlock = fetchedData;
  const itemsSource = activeBlock?.posts || [];

  const formattedItems = useMemo(() => {
    return itemsSource.map((block) => ({
      id: block.id,
      category: activeBlock?.category?.name || "Breaking News",
      title: block.title,
      image:
        block.featured_desktop_image ||
        block.featured_desktop_image_left ||
        activeBlock?.featured_desktop_image_left ||
        "news/announcement.png",
      slug: `/post-detail/${block.id}`,
      rawData: block,
    }));
  }, [itemsSource, activeBlock]);

  const heroPost = useMemo(() => {
    if (!itemsSource[0]) return null;
    return {
      id: itemsSource[0].id,
      category: activeBlock?.category?.name || "Breaking News",
      title: itemsSource[0].title,
      image:
        itemsSource[0].featured_desktop_image ||
        itemsSource[0].featured_desktop_image_left ||
        activeBlock?.featured_desktop_image_left ||
        "news/newsHeroImg.png",
      slug: `/post-detail/${itemsSource[0].id}`,
      rawData: itemsSource[0],
      date: itemsSource[0].created_at
        ? new Date(itemsSource[0].created_at).toLocaleDateString("en-US", {
            month: "short",
            day: "numeric",
            year: "numeric",
          })
        : "July 5, 2026",
    };
  }, [itemsSource, activeBlock]);

  const totalPages = Math.ceil(formattedItems.length / itemsPerPage);

  const currentItems = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return formattedItems.slice(start, start + itemsPerPage);
  }, [formattedItems, currentPage, itemsPerPage]);

  const handleCardClick = (item) => {
    navigate(item.slug, { state: item.rawData });
  };

  // --- LOADING & ERROR SCREENS (Placed after Hooks to avoid violations) ---
  if (isLoading) {
    return <Loading />;
  }

  if (fetchError || itemsSource.length === 0) {
    return (
      <div className="text-center py-24">
        <h3 className="text-xl font-bold text-slate-800">Page Not Found</h3>
        <button
          onClick={() => navigate(-1)}
          className="mt-4 text-sm text-[#72091c] font-bold underline cursor-pointer">
          Return to previous page
        </button>
      </div>
    );
  }
  // console.log(activeBlock, "active l");
  return (
    <>
      {/* <Hero heroPost={heroPost} /> */}
      <section className="bg-nude py-16 px-4 ">
        <div className="cusContainer mx-auto text-center">
          <h2
            className="text-3xl font-extrabold text-gray-900 mb-3"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.title,
            }}
          />
          <p
            className="text-sm md:text-base text-gray-600 mb-12 max-w-2xl mx-auto font-medium"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.short_description,
            }}></p>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-8 mb-12">
            {currentItems.map((item) => (
              <div
                key={item.id}
                onClick={() => handleCardClick(item)}
                className="relative group h-[400px] w-full overflow-hidden rounded-3xl shadow-md cursor-pointer">
                <img
                  src={item.image}
                  alt="Preview"
                  className="absolute inset-0 w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
                />
                <div className="absolute bottom-0 left-0 right-0 h-1/2 bg-gradient-to-t from-dark-red/60 to-transparent pointer-events-none" />
                <div className="absolute bottom-0 left-0 right-0 p-5 text-left">
                  <span
                    className="text-[10px] font-semibold text-white uppercase tracking-widest block mb-1"
                    dangerouslySetInnerHTML={{ __html: item.category }}></span>
                  <div
                    className="text-white lg:text-lg  mb-4 line-clamp-2"
                    dangerouslySetInnerHTML={{ __html: item.title }}
                  />
                  <div>
                    <RedButton
                      text="Read More"
                      className="py-1.5 px-3.5 text-sm border-dark-red "
                      onClick={(e) => {
                        e.stopPropagation();
                        handleCardClick(item);
                      }}
                    />
                  </div>
                </div>
              </div>
            ))}
          </div>

          {totalPages > 1 && (
            <div className="flex items-center justify-center gap-2 mt-12">
              {/* <RedButton
                text="Previous"
                onClick={() => setCurrentPage((p) => p - 1)}
                className="border-none border-white"
              /> */}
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
                  className={`w-8 h-8 text-xs font-bold rounded-full ${currentPage === i + 1 ? "bg-dark-red text-white" : "border bg-white"}`}>
                  {i + 1}
                </button>
              ))}
              <button
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((p) => p + 1)}
                className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
                Next
              </button>
            </div>
          )}
        </div>
      </section>
    </>
  );
};

export default CategoryGridPage;
