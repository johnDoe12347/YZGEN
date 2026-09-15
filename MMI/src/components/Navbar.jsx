import { RxHamburgerMenu, RxCross1 } from "react-icons/rx";
import { AnimatePresence, motion } from "framer-motion";
import { pages } from "../constants";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { useEffect, useRef, useState } from "react";
import "../i18n";
import { useTranslation } from "react-i18next";
import { cn } from "../utils";
import { FaGlobeAmericas } from "react-icons/fa";
import { IoChevronDown } from "react-icons/io5";

const Navbar = ({ className }) => {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const location = useLocation();
  const { t, i18n } = useTranslation();
  const navigate = useNavigate();

  const [openDropdown, setOpenDropdown] = useState(null); // 'products', 'language', or null
  const [isMobileProductsOpen, setIsMobileProductsOpen] = useState(false);

  const productDropdownRef = useRef(null);
  const langDropdownRef = useRef(null);

  const languages = [
    { label: "English", value: "en" },
    { label: "မြန်မာ", value: "mm" },
  ];

  const currentLanguage =
    languages.find((lang) => lang.value === i18n.language)?.label || "English";

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (
        openDropdown === "products" &&
        productDropdownRef.current &&
        !productDropdownRef.current.contains(event.target)
      ) {
        setOpenDropdown(null);
      }
      if (
        openDropdown === "language" &&
        langDropdownRef.current &&
        !langDropdownRef.current.contains(event.target)
      ) {
        setOpenDropdown(null);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, [openDropdown]);

  useEffect(() => {
    if (!isMenuOpen) {
      setIsMobileProductsOpen(false);
    }
  }, [isMenuOpen]);

  const servicePaths = ["/zapppartner", "/zappcashier", "/mmipossolution"];
  const isServiceActive = servicePaths.some((path) =>
    location.pathname.startsWith(path),
  );

  return (
    <>
      {/* Desktop Navbar */}
      <div className="sticky top-0 xl:px-0 z-50 bg-white shadow-sm">
        <div
          className={cn(
            "h-20 mx-auto cusContainer justify-between flex xl:p-4 p-2 items-center",
            className,
          )}>
          <Link
            to="/"
            className="inline-block cursor-pointer pl-2 lg:pl-0"
            aria-label="Go to homepage">
            <img src="/LogowithText.svg" alt="Company Logo" className="h-12" />
          </Link>
          <div className="hidden lg:flex items-center rounded-md font-regular">
            {pages.map((page, index) => {
              const isProductPage = t(page.name) === t("OurProducts");
              const isActive =
                location.pathname === page.path ||
                (isProductPage && isServiceActive);

              return (
                <div
                  className="xl:pl-5 relative"
                  key={index}
                  ref={isProductPage ? productDropdownRef : null}>
                  <motion.div
                    animate={{
                      color: isActive ? "#9046bf" : "black",
                      backgroundColor: isActive ? "white" : "transparent",
                    }}
                    whileHover={{ color: "#9046bf" }}
                    transition={{ duration: 0.1, ease: "easeInOut" }}
                    className="cursor-pointer px-3 py-2 nav relative flex items-center gap-2 rounded-md">
                    {/* Keep your original Link structure for normal pages, change ONLY the Products menu */}
                    {isProductPage ? (
                      <button
                        type="button"
                        className="flex items-center gap-1 font-inherit text-inherit bg-transparent border-none p-0 cursor-pointer outline-none"
                        onClick={(e) => {
                          e.preventDefault();
                          setOpenDropdown(
                            openDropdown === "products" ? null : "products",
                          );
                        }}>
                        <span
                          className={
                            isActive ? "font-bold text-[#9046bf]" : "text-black"
                          }>
                          {t(page.name)}
                        </span>
                        {/* <IoChevronDown
                          className={cn(
                            "text-sm transition-transform duration-200 ml-0.5 text-black",
                            openDropdown === "products"
                              ? "rotate-180 text-[#9046bf]"
                              : "",
                          )}
                        /> */}
                      </button>
                    ) : (
                      <Link to={page.path}>
                        <span
                          className={
                            isActive ? "font-bold text-[#9046bf]" : "text-black"
                          }>
                          {t(page.name)}
                        </span>
                      </Link>
                    )}
                  </motion.div>

                  {/* Desktop Dropdown Sub Menu */}
                  <AnimatePresence>
                    {isProductPage && openDropdown === "products" && (
                      <motion.div
                        initial={{ opacity: 0, y: 5 }}
                        animate={{ opacity: 1, y: 0 }}
                        exit={{ opacity: 0, y: 5 }}
                        transition={{ duration: 0.15, ease: "easeInOut" }}
                        className="absolute left-0 top-full pt-2 z-50 xl:w-[280px] lg:w-[240px]">
                        <div className="py-2 bg-white text-black shadow-lg rounded-md font-regular px-2 dropDown">
                          <Link
                            to="/zapp-partner"
                            className="block px-5 py-3 transition-colors"
                            onClick={() => setOpenDropdown(null)}>
                            <span>{t("ZappPartner")}</span>
                          </Link>
                          <Link
                            to="/zapp-cashier"
                            className="block px-5 py-3 transition-colors"
                            onClick={() => setOpenDropdown(null)}>
                            <span>{t("ZappCashier")}</span>
                          </Link>
                          <Link
                            to="/mmi-pos-solution"
                            className="block px-5 py-3 transition-colors"
                            onClick={() => setOpenDropdown(null)}>
                            <span>{t("MMI")}</span>
                          </Link>
                        </div>
                      </motion.div>
                    )}
                  </AnimatePresence>
                </div>
              );
            })}
          </div>

          {/* Language Selector */}
          <div
            className="hidden lg:flex justify-center items-center mr-5"
            ref={langDropdownRef}>
            <div className="relative">
              <div
                onClick={() =>
                  setOpenDropdown(
                    openDropdown === "language" ? null : "language",
                  )
                }
                className="min-w-[140px] flex items-center gap-3 bg-white border border-gray-200 rounded-full px-4 py-2.5 shadow-sm cursor-pointer hover:border-gray-300 transition-all duration-200">
                <FaGlobeAmericas className="text-gray-600 text-sm" />
                <span className="text-sm text-gray-700">{currentLanguage}</span>
                <IoChevronDown
                  className={cn(
                    "text-gray-500 text-sm transition-transform duration-200",
                    openDropdown === "language" ? "rotate-180" : "",
                  )}
                />
              </div>

              <div
                className={cn(
                  "absolute top-[115%] right-0 min-w-[140px] bg-white border border-gray-200 rounded-2xl shadow-xl overflow-hidden z-50 transition-all duration-200",
                  openDropdown === "language"
                    ? "opacity-100 visible translate-y-0"
                    : "opacity-0 invisible -translate-y-2",
                )}>
                {languages.map((lang) => (
                  <div
                    key={lang.value}
                    onClick={() => {
                      i18n.changeLanguage(lang.value);
                      setOpenDropdown(null);
                    }}
                    className={cn(
                      "px-5 py-3 text-sm font-medium cursor-pointer transition-all duration-150 hover:bg-[#f5f3ff] hover:text-[#9046bf]",
                      i18n.language === lang.value
                        ? "bg-[#f5f3ff] text-[#9046bf]"
                        : "text-gray-700",
                    )}>
                    {lang.label}
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Mobile Trigger Header Layout */}
      {!isMenuOpen && (
        <div className="text-4xl lg:hidden absolute top-0 right-0 p-6 cursor-pointer z-50 flex justify-center items-center gap-4">
          <div className="relative">
            <div
              onClick={() =>
                setOpenDropdown(openDropdown === "language" ? null : "language")
              }
              className="min-w-[120px] flex items-center gap-2 bg-white border border-gray-200 rounded-full px-3 py-1.5 shadow-sm cursor-pointer">
              <FaGlobeAmericas className="text-gray-600 text-xs" />
              <span className="text-xs font-medium text-gray-700">
                {currentLanguage}
              </span>
              <IoChevronDown
                className={cn(
                  "text-gray-500 text-xs transition-transform",
                  openDropdown === "language" ? "rotate-180" : "",
                )}
              />
            </div>

            <div
              className={cn(
                "absolute top-[115%] right-0 min-w-[130px] bg-white border border-gray-200 rounded-xl shadow-xl overflow-hidden z-50 transition-all duration-200",
                openDropdown === "language"
                  ? "opacity-100 visible translate-y-0"
                  : "opacity-0 invisible -translate-y-2",
              )}>
              {languages.map((lang) => (
                <div
                  key={lang.value}
                  onClick={() => {
                    i18n.changeLanguage(lang.value);
                    setOpenDropdown(null);
                  }}
                  className="px-4 py-2.5 text-xs font-medium text-gray-700 hover:bg-purple-50">
                  {lang.label}
                </div>
              ))}
            </div>
          </div>
          <RxHamburgerMenu
            onClick={() => setIsMenuOpen(true)}
            className="text-black text-3xl"
          />
        </div>
      )}

      {/* Mobile Drawer Panel */}
      <AnimatePresence>
        {isMenuOpen && (
          <motion.div
            initial={{ x: "100%" }}
            animate={{ x: "0%" }}
            exit={{ x: "100%" }}
            transition={{ duration: 0.3, ease: "easeInOut" }}
            className="fixed lg:hidden top-0 left-0 w-full h-full bg-white flex flex-col items-start text-left text-black justify-start font-semibold text-lg z-50 shadow-2xl">
            <div
              className="absolute top-0 p-8 right-0 text-2xl cursor-pointer text-black"
              onClick={() => setIsMenuOpen(false)}>
              <RxCross1 className="font-bold" />
            </div>

            <ul className="space-y-4 w-full text-xl mt-24 font-bold px-6">
              {pages.map((page, index) => {
                const isProductPage = t(page.name) === t("OurProducts");
                const isActive = location.pathname === page.path;

                return (
                  <div key={index} className="w-full">
                    <motion.div
                      animate={
                        isActive ? { color: "#9046bf" } : { color: "#000000" }
                      }
                      className="cursor-pointer pl-4 py-2 flex items-center justify-between w-full border-b border-gray-50">
                      {isProductPage ? (
                        <div
                          className="flex items-center justify-between w-full py-2"
                          onClick={() =>
                            setIsMobileProductsOpen(!isMobileProductsOpen)
                          }>
                          <span>{t(page.name)}</span>
                          <IoChevronDown
                            className={cn(
                              "transition-transform duration-200 text-sm",
                              isMobileProductsOpen ? "rotate-180" : "",
                            )}
                          />
                        </div>
                      ) : (
                        <Link
                          to={page.path}
                          onClick={() => setIsMenuOpen(false)}
                          className="w-full py-2 block">
                          {t(page.name)}
                        </Link>
                      )}
                    </motion.div>

                    <AnimatePresence>
                      {isProductPage && isMobileProductsOpen && (
                        <motion.div
                          initial={{ height: 0, opacity: 0 }}
                          animate={{ height: "auto", opacity: 1 }}
                          exit={{ height: 0, opacity: 0 }}
                          transition={{ duration: 0.25 }}
                          className="pl-8 bg-gray-50 rounded-lg text-base overflow-hidden">
                          <Link
                            to="/zapppartner"
                            className="block py-3 border-b border-gray-100 text-gray-700"
                            onClick={() => setIsMenuOpen(false)}>
                            {t("ZappPartner")}
                          </Link>
                          <Link
                            to="/zappcashier"
                            className="block py-3 border-b border-gray-100 text-gray-700"
                            onClick={() => setIsMenuOpen(false)}>
                            {t("ZappCashier")}
                          </Link>
                          <Link
                            to="/mmipossolution"
                            className="block py-3 text-gray-700"
                            onClick={() => setIsMenuOpen(false)}>
                            {t("MMI")}
                          </Link>
                        </motion.div>
                      )}
                    </AnimatePresence>
                  </div>
                );
              })}
            </ul>
          </motion.div>
        )}
      </AnimatePresence>
    </>
  );
};

export default Navbar;
