import React, { useEffect, useState } from "react";
import { Outlet, ScrollRestoration, useLocation } from "react-router-dom";
import TopBar from "./components/HomeSection/TopBar";
import Navbar from "./components/Navbar";
import Logo from "./components/HomeSection/Logo";
import Footer from "./components/HomeSection/Footer";
import { SEO_DATA } from "./config/seoConfig";
import { SEO } from "./components/SEO";

const Layout = () => {
  const [isScrolled, setIsScrolled] = useState(false);
  const [isPageLoading, setIsPageLoading] = useState(false);
  const location = useLocation();
  useEffect(() => {
    const handleScroll = () => {
      setIsScrolled(window.scrollY > 300);
    };
    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  useEffect(() => {
    setIsScrolled(false);
  }, [location.pathname]);
  const currentSEO = SEO_DATA[location.pathname] || {
    title: "MM Invest",
    description: "MM Invest - Zapp & POS Solutions",
    focusKeyword: "MM Invest",
  };
  return (
    <>
      <SEO
        title={currentSEO.title}
        description={currentSEO.description}
        focusKeyword={currentSEO.focusKeyword}
      />
      <Navbar />
      {isPageLoading && (
        <div className="flex py-32 w-full flex-col items-center justify-center">
          <div className="flex flex-col items-center space-y-3">
            <div className="flex space-x-2">
              <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500 [animation-delay:-0.3s]" />
              <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500 [animation-delay:-0.15s]" />
              <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500" />
            </div>
            <span className="text-xs font-semibold text-slate-600 tracking-wide uppercase animate-pulse">
              Fetching data
            </span>
          </div>
        </div>
      )}
      <div className="bg-[#f9f8ff]">
        <Outlet />
      </div>
      <ScrollRestoration />
      <Footer />
      {/* </div> */}
    </>
  );
};

export default Layout;
