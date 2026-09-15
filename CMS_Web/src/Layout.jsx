import React, { useEffect, useState } from "react";
import { Outlet, useLocation } from "react-router-dom";
import TopBar from "./TopBar";
import Navbar from "./Components/Navbar";
import Footer from "./Components/Footer";
import ScrollToTop from "./ScrollToTop";
import TemplateNo7 from "./Components/Templates/TemplateNo7";

const Layout = () => {
  const location = useLocation();
  const isPreviewMode = location.pathname.includes("/template/preview/");
  const [showScrollBtn, setShowScrollBtn] = useState(false);
  const isContactPage = location.pathname === "/contact";
  useEffect(() => {
    const handleScroll = () => {
      if (window.scrollY > 300) {
        setShowScrollBtn(true);
      } else {
        setShowScrollBtn(false);
      }
    };

    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  const scrollToTop = () => {
    window.scrollTo({
      top: 0,
      behavior: "smooth",
    });
  };
  return (
    <>
      {/* <TopBar /> */}

      {/* {isPreviewMode && (
        <div className="absolute top-0 left-0 text-orange right-0 z-50 bg-warning text-center py-4 font-bold tracking-wide text-dark">
          PREVIEW MODE!
        </div>
      )} */}
      {isPreviewMode && (
        <div className="absolute top-0 left-0 text-orange right-0 z-50 bg-warning text-center py-4 font-bold tracking-wide text-dark">
          PREVIEW MODE!
        </div>
      )}
      <div className=" bg-no-repeat relative min-h-screen bg-[length:500px_170px] bg-nude">
        <ScrollToTop />
        <Navbar />
        <div>
          <Outlet />
        </div>
        {showScrollBtn && (
          <button
            onClick={scrollToTop}
            aria-label="Scroll to top"
            className="fixed bottom-8 right-8 z-50 bg-dark-red hover:bg-red-900 text-white p-3.5 rounded-full border border-white/50 shadow-2xl transition-all duration-300 transform hover:scale-110 cursor-pointer focus:outline-none">
            <svg
              xmlns="http://www.w3.org/2000/svg"
              className="h-6 w-6"
              fill="none"
              viewBox="0 0 24 24"
              stroke="currentColor"
              strokeWidth={2.5}>
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M5 10l7-7m0 0l7 7m-7-7v18"
              />
            </svg>
          </button>
        )}
      </div>
      {!isContactPage && <TemplateNo7 />}
      <Footer />
    </>
  );
};

export default Layout;
