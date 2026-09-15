import React, { useState, useEffect, useRef } from "react";
import {
  FaCaretDown,
  FaBars,
  FaXmark,
  FaFacebookF,
  FaLinkedinIn,
  FaTiktok,
  FaYoutube,
} from "react-icons/fa6";
import { TiArrowSortedDown } from "react-icons/ti";
import { FiSearch } from "react-icons/fi";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { IoIosArrowForward, IoLogoTwitter } from "react-icons/io";
import { useMenuItems } from "../Hooks/useMenuItems";
import { useTranslation } from "react-i18next";
import { useSearch } from "../Hooks/useSearch";
import { stripHtml } from "../utils/scriptHtml";
import { getSearchResultPath } from "../utils/getSearchResultPath";
import { TbWorld } from "react-icons/tb";
import { config } from "../../env.config";

const languages = [
  { code: "en", label: "English" },
  { code: "my", label: "Myanmar" },
  { code: "ch", label: "Chinese" },
];

const mockApiResponse = {
  data: [
    {
      id: 1,
      name: "Home",
      slug: "Home",
      menu_route: "/home",
      status: "published",
      sort_order: 1,
      menu_items: [
        {
          id: 102,
          title: "Award & Achievement",
          menu_item_group: "General",
          route_url: "/awards",
        },
        {
          id: 103,
          title: "Latest News",
          menu_item_group: "General",
          route_url: "/news",
        },
        {
          id: 104,
          title: "Announcement",
          menu_item_group: "General",
          route_url: "/announcement",
        },
        {
          id: 105,
          title: "Promotion",
          menu_item_group: "General",
          route_url: "/promotion",
        },
      ],
    },
    {
      id: 13,
      name: "About MOB",
      slug: "AboutMOB",
      menu_route: "/about",
      status: "published",
      sort_order: 2,
      menu_items: [
        {
          id: 101,
          title: "Corporate Profile",
          menu_item_group: "Overview",
          route_url: "/corporate",
        },
        {
          id: 201,
          title: "Our Leadership",
          menu_item_group: "Overview",
          route_url: "/leadership",
        },
        {
          id: 201,
          title: "Corporate Governance",
          menu_item_group: "Overview",
          route_url: "/leadership",
        },
        {
          id: 201,
          title: "Sustainability (CSR)",
          menu_item_group: "Overview",
          route_url: "/csr",
        },
      ],
    },
    {
      id: 14,
      name: "Personal",
      slug: "personal",
      menu_route: "/personal",
      status: "published",
      sort_order: 3,
      menu_items: [
        {
          id: 501,
          title: "Current Account",
          menu_item_group: "Deposit",
          route_url: "/personal/current-account",
        },
        {
          id: 502,
          title: "Saving",
          menu_item_group: "Deposit",
          route_url: "/personal/saving",
        },
        {
          id: 503,
          title: "E-saving",
          menu_item_group: "Deposit",
          route_url: "/personal/e-saving",
        },
        {
          id: 504,
          title: "Fixed Deposit",
          menu_item_group: "Deposit",
          route_url: "/personal/fixed-deposit",
        },
        {
          id: 601,
          title: "Education Loan",
          menu_item_group: "Flexi Loan",
          route_url: "/personal/education-loan",
        },
        {
          id: 602,
          title: "Government & Commercial Staff Loan",
          menu_item_group: "Flexi Loan",
          route_url: "/personal/staff-loan",
        },
        {
          id: 701,
          title: "Local Remittance",
          menu_item_group: "Remittance",
          route_url: "/personal/local-remittance",
        },
        {
          id: 702,
          title: "International Remittance",
          menu_item_group: "Remittance",
          route_url: "/personal/international-remittance",
        },
        {
          id: 801,
          title: "Foreign Currencies Account",
          menu_item_group: "International Banking",
          route_url: "/personal/fcy-account",
        },
        {
          id: 802,
          title: "Foreign Exchange",
          menu_item_group: "International Banking",
          route_url: "/personal/fx",
        },
        {
          id: 901,
          title: "MPU Debit Card",
          menu_item_group: "Card Services",
          route_url: "/personal/debit-card",
        },
        {
          id: 902,
          title: "MPU Credit Card",
          menu_item_group: "Card Services",
          route_url: "/personal/credit-card",
        },
      ],
    },
    {
      id: 15,
      name: "Business",
      slug: "business",
      menu_route: "-",
      status: "published",
      sort_order: 4,
      menu_items: [
        {
          id: 301,
          title: "Deposit",
          menu_item_group: "Deposit",
          route_url: "/business/deposit",
        },
        {
          id: 303,
          title: "Loan",
          menu_item_group: "Loans",
          route_url: "/business/loan",
        },
        {
          id: 303,
          title: "Remittance",
          menu_item_group: "Loans",
          route_url: "/business/remittance",
        },
        {
          id: 303,
          title: "International Banking",
          menu_item_group: "Loans",
          route_url: "/business/international-banking",
        },
      ],
    },
    {
      id: 15,
      name: "Smart Banking",
      slug: "business",
      menu_route: "-",
      status: "published",
      sort_order: 4,
      menu_items: [
        {
          id: 301,
          title: "Mobile Banking",
          menu_item_group: "Mobile Banking",
          route_url: "/smartBanking/mobileBanking",
        },
        {
          id: 303,
          title: "Internet Banking",
          menu_item_group: "Internet Banking",
          route_url: "/smartBanking/internetBanking",
        },
        {
          id: 303,
          title: "O Pay",
          menu_item_group: "O Pay",
          route_url: "/smartBanking/opay",
        },
      ],
    },
    {
      id: 15,
      name: "Careers",
      slug: "careers",
      menu_route: "/careers",
      status: "published",
      sort_order: 4,
      menu_items: [],
    },
  ],
};

const categoryIcons = {
  Deposit: "personalIcon.svg",
  "Flexi Loan": "personalIcon.svg",
  Remittance: "personalIcon.svg",
  "International Banking": "personalIcon.svg",
  "Card Services": "personalIcon.svg",
};
const socialMediaUrls = config.VITE_SOCIAL_MEDIA_URLS;
const signInUrl = config.VITE_SIGN_IN_URL;
const Navbar = () => {
  const { i18n } = useTranslation();
  const currentLang = i18n.language || "en";
  const [activeMenu, setActiveMenu] = useState(null);
  const [mobileMenu, setMobileMenu] = useState(false);
  const [activeCategoryIdx, setActiveCategoryIdx] = useState(null);
  const [activeMobileMenu, setActiveMobileMenu] = useState(null);
  const [langOpen, setLangOpen] = useState(false);
  const [signInOpen, setSignInOpen] = useState(false);
  const [isScrolled, setIsScrolled] = useState(false);
  const [searchQuery, setSearchQuery] = useState("");
  const [debouncedQuery, setDebouncedQuery] = useState("");
  const [isSearchOpen, setIsSearchOpen] = useState(false);
  const navigate = useNavigate();
  // const searchRef = useRef(null);
  const desktopSearchRef = useRef(null);
  const mobileSearchRef = useRef(null);
  const timeoutRef = useRef(null);
  const location = useLocation();
  const currentPath = location.pathname;
  const { data: Menus, isLoading } = useMenuItems();
  useEffect(() => {
    const handleScroll = () => {
      if (window.scrollY > 10) {
        setIsScrolled(true);
      } else {
        setIsScrolled(false);
      }
    };

    window.addEventListener("scroll", handleScroll);
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  // Debounce user input (300ms delay to prevent spamming APIs while typing)
  useEffect(() => {
    const handler = setTimeout(() => {
      setDebouncedQuery(searchQuery);
    }, 300);

    return () => clearTimeout(handler);
  }, [searchQuery]);
  const handleMouseEnter = (index, hasSubmenu) => {
    if (timeoutRef.current) clearTimeout(timeoutRef.current);
    if (hasSubmenu) {
      setActiveMenu(index);
      setActiveCategoryIdx(0);
    }
  };

  // Helper function to handle mouse leave with a slight delay
  const handleMouseLeave = (hasSubmenu) => {
    if (hasSubmenu) {
      timeoutRef.current = setTimeout(() => {
        setActiveMenu(null);
        setActiveCategoryIdx(null);
      }, 300);
    }
  };
  // Execute Search Query
  const { data: searchResults, isLoading: isSearchLoading } = useSearch(
    debouncedQuery,
    currentLang,
  );
  // Extract all backend entities into a single display list
  const formatAllResults = () => {
    const data = searchResults?.data || {};
    const results = [];

    // 1. Pages (Prioritizing Menu Name / Item Title)
    (data.pages || []).forEach((page) => {
      const primaryTitle =
        page.menu_item?.title || page.menu?.name || page.title;
      results.push({
        id: `page-${page.id}`,
        title: stripHtml(primaryTitle),
        description: stripHtml(
          page.short_description || page.category?.short_description,
        ),
        slug: page.slug,
        route_url: page.route_url,
        link_uri: page.link_uri,
        entityType: "page",
        badge: page.menu?.name ? `Menu: ${stripHtml(page.menu.name)}` : "Page",
      });
    });

    // 2. Posts / News / Announcements
    (data.posts || []).forEach((post) => {
      results.push({
        id: `post-${post.id}`,
        title: stripHtml(post.title),
        description: stripHtml(post.short_description || post.content),
        slug: post.slug,
        route_url: post.route_url,
        entityType: "post",
        badge: "Article / Post",
      });
    });

    // 3. Categories
    (data.categories || []).forEach((cat) => {
      results.push({
        id: `cat-${cat.id}`,
        title: stripHtml(cat.name),
        description: stripHtml(cat.short_description),
        slug: cat.slug,
        entityType: "category",
        badge: "Category",
      });
    });

    // 4. Job Careers
    (data.job_careers || []).forEach((job) => {
      results.push({
        id: `job-${job.id}`,
        title: stripHtml(job.title || job.name || "Career Opportunity"),
        description: stripHtml(job.short_description || job.location),
        id: job.id,
        entityType: "job_career",
        badge: "Career",
      });
    });

    // 5. Branches / ATMs
    (data.branches || []).forEach((branch) => {
      results.push({
        id: `branch-${branch.id}`,
        title: stripHtml(branch.name || branch.title),
        description: stripHtml(branch.address || branch.location),
        entityType: "branch",
        badge: "Branch / ATM",
      });
    });

    // 6. Documents / PDFs
    (data.documents || []).forEach((doc) => {
      results.push({
        id: `doc-${doc.id}`,
        title: stripHtml(doc.title),
        description: doc.posted_year ? `Posted: ${doc.posted_year}` : "",
        file_path: doc.file_path,
        entityType: "document",
        badge: "Document",
      });
    });

    // 7. FAQs
    (data.faqs || []).forEach((faq) => {
      results.push({
        id: `faq-${faq.id}`,
        title: stripHtml(faq.question || faq.title),
        description: stripHtml(faq.answer || faq.short_description),
        entityType: "faq",
        badge: "FAQ",
      });
    });

    return results;
  };

  const formattedResults = formatAllResults();
  useEffect(() => {
    const handleClickOutside = (event) => {
      const isOutsideDesktop =
        desktopSearchRef.current &&
        !desktopSearchRef.current.contains(event.target);

      const isOutsideMobile =
        mobileSearchRef.current &&
        !mobileSearchRef.current.contains(event.target);

      // Close only if click is outside both desktop and mobile search containers
      if (isOutsideDesktop && isOutsideMobile) {
        setIsSearchOpen(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  const handleResultClick = () => {
    setIsSearchOpen(false);
    setSearchQuery("");
  };

  const currentSelectedLangObj = languages.find(
    (lang) => lang.code === currentLang,
  );
  const desktopNavRef = useRef(null);
  const handleLanguageChange = (langCode) => {
    i18n.changeLanguage(langCode);
    setLangOpen(false);
  };

  useEffect(() => {
    const handleOutsideClick = (event) => {
      if (
        desktopNavRef.current &&
        !desktopNavRef.current.contains(event.target)
      ) {
        setActiveMenu(null);
      }
    };
    document.addEventListener("mousedown", handleOutsideClick);
    return () => document.removeEventListener("mousedown", handleOutsideClick);
  }, []);

  const handleMenuClick = (index, hasSubmenu) => {
    if (!hasSubmenu) return;

    // Reset active panel category back to the first one whenever a menu shifts
    setActiveCategoryIdx(0);
    setActiveMenu(activeMenu === index ? null : index);
  };
  const generateNavbars = () => {
    const apiMenus = Menus?.data || [];

    return apiMenus.map((menu) => {
      const hasChildren = menu.menu_items && menu.menu_items.length > 0;

      if (!hasChildren) {
        return {
          title: menu.name,
          slug: menu.slug,
          path: menu.menu_route !== "-" ? menu.menu_route : "/",
          isCategorized: false,
          megaMenu: [],
        };
      }

      // Fix: Filter down to valid group names that aren't missing or "-"
      const uniqueGroups = [
        ...new Set(
          menu.menu_items
            .map((item) => item.menu_item_group)
            .filter((g) => g && g !== "-"),
        ),
      ];

      const isCategorized = uniqueGroups.length > 0;

      if (isCategorized) {
        const groups = {};
        menu.menu_items.forEach((item) => {
          // Fallback to a generic bucket if an item is missing a group inside a categorized menu
          const groupName =
            item.menu_item_group && item.menu_item_group !== "-"
              ? item.menu_item_group
              : "General";

          if (!groups[groupName]) {
            groups[groupName] = {
              categoryName: groupName,
              icon: categoryIcons[groupName] || "defaultIcon.svg",
              links: [],
            };
          }
          groups[groupName].links.push({
            label: item.title,
            path: item.route_url !== "-" ? item.route_url : "#",
          });
        });

        return {
          title: menu.name,
          slug: menu.slug,
          icon: <FaCaretDown className="text-[10px]" />,
          isCategorized: true,
          megaMenu: Object.values(groups),
        };
      } else {
        // Fix: Moved your flat dropdown column-splitting chunk logic here where it belongs!
        const allItems = menu.menu_items.map((item) => ({
          label: item.title,
          path: item.route_url !== "-" ? item.route_url : "#",
        }));

        const megaMenu = [[], [], []];
        let col1Size =
          allItems.length <= 10
            ? allItems.length
            : Math.min(10, Math.max(5, Math.ceil(allItems.length / 3)));

        megaMenu[0] = allItems.slice(0, col1Size);
        const remainingItems = allItems.slice(col1Size);
        remainingItems.forEach((item, index) => {
          megaMenu[(index % 2) + 1].push(item);
        });

        return {
          title: menu.name,
          slug: menu.slug,
          icon: <FaCaretDown className="text-[10px]" />,
          isCategorized: false,
          megaMenu: megaMenu.filter((col) => col.length > 0),
        };
      }
    });
  };

  const navbars = generateNavbars();
  // console.log(navbars, "menu text");

  return (
    <>
      {/* TOP UTILITY LINE */}
      {/* <div className=""> */}
      <div className="w-full border-b border-dark-red bg-white">
        <div className="cusContainer flex justify-between items-center mx-auto py-2 px-4 lg:px-0">
          {/* 1. LEFT SECTION: Social Links */}
          <div className=" w-1/4">
            <div className="flex justify-start space-x-2 items-center">
              <a href={socialMediaUrls.facebook} target="_blank">
                <FaFacebookF />
              </a>
              <a href={socialMediaUrls.linkIn} target="_blank">
                <FaLinkedinIn />
              </a>
              <a href={socialMediaUrls.tiktok} target="_blank">
                <FaTiktok />
              </a>
              <a href={socialMediaUrls.youtube} target="_blank">
                <FaYoutube />
              </a>
            </div>
          </div>

          {/* 3. RIGHT SECTION: Language Dropdown */}
          <div className="flex flex-col md:flex-row md:justify-end items-stretch md:items-center gap-4 md:gap-6 lg:gap-8 md:text-base text-sm font-medium text-gray-800 select-none w-full">
            {/* MIDDLE SECTION: Search, Contact, Branch/ATM */}
            <div className="flex flex-col sm:flex-row items-stretch sm:items-center gap-4 sm:gap-6 lg:gap-8 w-full md:w-auto">
              {/* Search Input */}
              {/* GLOBAL SEARCH INPUT & DROPDOWN */}
              <div
                ref={desktopSearchRef}
                className="lg:relative hidden lg:block w-full sm:w-56 xl:w-72 text-gray-800 border border-gray-300 rounded-3xl bg-white">
                <input
                  type="text"
                  placeholder="Search..."
                  value={searchQuery}
                  onChange={(e) => {
                    setSearchQuery(e.target.value);
                    setIsSearchOpen(true);
                  }}
                  onFocus={() => setIsSearchOpen(true)}
                  className="w-full rounded-md py-1 px-3 pr-8 text-xs outline-none bg-transparent placeholder:text-gray-400 sm:text-sm md:text-base"
                />
                <FiSearch className="absolute right-2.5 top-1/2 -translate-y-1/2 text-dark-red pointer-events-none" />

                {/* SEARCH RESULTS DROPDOWN */}
                {isSearchOpen && debouncedQuery.trim().length >= 2 && (
                  <div className="absolute left-0 top-full mt-2 bg-white rounded-md shadow-2xl border border-gray-100 overflow-hidden z-50 max-h-80 overflow-y-auto w-72 sm:w-80">
                    {isSearchLoading ? (
                      <div className="p-4 text-center text-xs text-gray-400">
                        Searching...
                      </div>
                    ) : formattedResults.length > 0 ? (
                      <div className="py-2 divide-y divide-gray-100">
                        {formattedResults.map((item) => {
                          const targetPath = getSearchResultPath(item);
                          const isExternalOrFile =
                            targetPath.startsWith("http");
                          return isExternalOrFile ? (
                            <a
                              key={item.id}
                              href={targetPath}
                              target="_blank"
                              rel="noopener noreferrer"
                              onClick={handleResultClick}
                              className="block px-3 py-2.5 hover:bg-red-50/50 transition-colors text-left">
                              <div className="flex items-center justify-between gap-2">
                                <p className="md:text-base text-sm font-semibold text-gray-800 line-clamp-1">
                                  {item.title}
                                </p>
                                <span className="text-[9px] bg-gray-100 text-gray-600 px-1.5 py-0.5 rounded font-medium shrink-0">
                                  {item.badge}
                                </span>
                              </div>
                              {item.description && (
                                <p className="text-[10px] text-gray-500 line-clamp-1 mt-0.5">
                                  {item.description}
                                </p>
                              )}
                            </a>
                          ) : (
                            <Link
                              key={item.id}
                              to={targetPath}
                              onClick={handleResultClick}
                              className="block px-3 py-2.5 hover:bg-red-50/50 transition-colors text-left">
                              <div className="flex items-center justify-between gap-2">
                                <p className="text-xs font-semibold text-gray-800 line-clamp-1">
                                  {item.title}
                                </p>
                                <span className="text-[9px] bg-red-50 text-dark-red px-1.5 py-0.5 rounded font-medium shrink-0">
                                  {item.badge}
                                </span>
                              </div>
                              {item.description && (
                                <p className="text-[10px] text-gray-500 line-clamp-1 mt-0.5">
                                  {item.description}
                                </p>
                              )}
                            </Link>
                          );
                        })}
                      </div>
                    ) : (
                      <div className="p-4 text-center text-xs text-gray-400">
                        No results found for "{debouncedQuery}"
                      </div>
                    )}
                  </div>
                )}
              </div>

              {/* Contact & Branch Links */}
              <div className="flex items-center md:justify-between justify-end gap-4 sm:gap-6">
                <a
                  href="/contact"
                  className="flex items-center gap-1.5 hover:opacity-80 transition-opacity whitespace-nowrap  lg:text-base text-sm">
                  <span className="hidden md:block">Contact</span>
                  <img
                    src="/contactIcon.svg"
                    alt="Contact Icon"
                    className="w-6 h-6"
                  />
                </a>

                <a
                  href="/branch"
                  className="flex items-center gap-1.5 hover:opacity-80 transition-opacity whitespace-nowrap lg:text-base text-sm">
                  <span className="hidden md:block">Branch/ATM</span>
                  <img
                    src="/branchIcon.svg"
                    alt="Branch Icon"
                    className="w-6 h-6"
                  />
                </a>
              </div>

              <div className="md:flex hidden relative">
                <button
                  onClick={() => setLangOpen((prev) => !prev)}
                  className="flex items-center gap-1 hover:opacity-80 cursor-pointer lg:text-base text-sm font-medium">
                  {currentSelectedLangObj
                    ? currentSelectedLangObj.label
                    : "Language"}
                  <TiArrowSortedDown className="text-sm" />
                </button>

                {langOpen && (
                  <div className="absolute right-0 top-full mt-2 bg-white rounded-2xl shadow-xl overflow-hidden z-50 w-28 border border-gray-100">
                    {languages.map((lang) => (
                      <div
                        key={lang.code}
                        className="px-3 py-2 text-sm lg:text-base text-gray-800 hover:bg-[#6B001A] hover:text-white cursor-pointer transition-colors"
                        onClick={() => {
                          i18n.changeLanguage(lang.code);
                          localStorage.setItem("app_lang", lang.code);
                          setLangOpen(false);
                        }}>
                        {lang.label}
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>
      {/* </div> */}

      {/* MAIN NAVIGATION ROW WITH VARIABLE RENDER PANELS */}
      <div
        className={`border-b border-gray-200/50 bg-white sticky top-0 z-40 transition-colors pt-3 duration-300 shadow-lg relative ${
          isScrolled ? "bg-white mt-2" : "bg-transparent"
        }`}>
        <div className="cusContainer mx-auto flex items-center justify-between px-4 lg:px-0 pb-2">
          <div className="flex items-center gap-2">
            <Link to="/">
              <img
                src="/mobNewLogo.svg"
                alt="MOB Logo"
                className="h-12 w-auto object-contain"
              />
            </Link>
          </div>

          <div
            ref={desktopNavRef}
            className="hidden md:flex items-center justify-center gap-1 xl:gap-3">
            {navbars.map((item, i) => {
              const hasSubmenu = item.megaMenu && item.megaMenu.length > 0;
              const wrapperClass = "relative select-none";

              // 1. CHECK IF THIS PARENT IS ACTIVE
              let isParentActive = false;

              if (!hasSubmenu) {
                isParentActive = currentPath === item.path;
              } else if (item.isCategorized) {
                isParentActive = item.megaMenu.some((group) =>
                  group.links?.some(
                    (menuItem) => menuItem.path === currentPath,
                  ),
                );
              } else {
                isParentActive = item.megaMenu.some((column) =>
                  column.some((menuItem) => menuItem.path === currentPath),
                );
              }

              // 2. DYNAMIC CLASS FOR THE PARENT TEXT/TAB
              const parentActiveClass = isParentActive
                ? "text-red-700 font-bold"
                : "text-black hover:text-red-700 font-medium";

              return (
                <div
                  key={i}
                  className={wrapperClass}
                  onMouseEnter={() => handleMouseEnter(i, hasSubmenu)}
                  onMouseLeave={() => handleMouseLeave(hasSubmenu)}>
                  {/* Render Link for ALL items so clicking ALWAYS navigates */}
                  {item.slug === "/" ? (
                    <Link
                      to={item.path || "/"}
                      onClick={() => setActiveMenu(null)}
                      className={`flex items-center gap-1 text-sm xl:text-[20px] lg:text-lg px-2.5 lg:px-3 py-2 transition-colors cursor-pointer whitespace-nowrap ${parentActiveClass}`}>
                      <span
                        dangerouslySetInnerHTML={{ __html: item.title }}></span>
                      {hasSubmenu && item.icon}
                    </Link>
                  ) : (
                    <Link
                      to={item.path || "#"}
                      onClick={() => setActiveMenu(null)}
                      className={`flex items-center gap-1 text-sm xl:text-[20px] lg:text-lg px-2.5 lg:px-3 py-2 transition-colors cursor-pointer whitespace-nowrap ${parentActiveClass}`}>
                      <span
                        dangerouslySetInnerHTML={{ __html: item.title }}></span>
                      {hasSubmenu && item.icon}
                    </Link>
                  )}

                  {activeMenu === i && hasSubmenu && (
                    <>
                      {item.isCategorized ? (
                        /* 1. SIDE-EXPANDING FLYOUT SUB-MENU */
                        <div className="hidden md:block absolute mt-2 top-full left-0 z-50 min-w-[220px] rounded-b-3xl  bg-white shadow-xl border border-gray-400/20 overflow-visible">
                          <div className="relative flex flex-col">
                            {item.megaMenu.map((group, idx) => {
                              const isActive = activeCategoryIdx === idx;
                              // const isFirst = idx === 0;
                              const isLast = idx === item.megaMenu.length - 1;
                              return (
                                <div
                                  key={idx}
                                  className="relative group/item"
                                  /* Hover to open category sub-items */
                                  onMouseEnter={() =>
                                    setActiveCategoryIdx(idx)
                                  }>
                                  <div
                                    className={`flex items-center justify-between gap-4 w-full text-left px-5 py-2.5 font-semibold text-sm xl:text-[20px] tracking-wide lg:text-lg transition-all border-b border-[#ffffff10] whitespace-nowrap cursor-pointer  ${isLast ? "rounded-b-3xl" : ""} ${
                                      isActive
                                        ? "text-white bg-dark-red"
                                        : "text-black hover:bg-gray-300/20 hover:text-dark-red"
                                    }`}>
                                    <div className="flex items-center gap-2">
                                      <span
                                        dangerouslySetInnerHTML={{
                                          __html: group.categoryName,
                                        }}></span>
                                    </div>
                                    <span className="text-[10px] opacity-70">
                                      <IoIosArrowForward />
                                    </span>
                                  </div>

                                  {/* RIGHT PANEL FLYOUT */}
                                  {isActive && group.links && (
                                    <div className="absolute top-0 left-full ml-px z-50 min-w-[220px] rounded-b-3xl overflow-hidden bg-white border border-gray-400/20 shadow-xl flex flex-col">
                                      {group.links.map((menuItem, index) => {
                                        const isSubItemActive =
                                          currentPath === menuItem.path;
                                        return (
                                          <Link
                                            key={index}
                                            to={menuItem.path}
                                            onClick={() => {
                                              setActiveMenu(null);
                                              setActiveCategoryIdx(null);
                                            }}
                                            className={`block font-medium text-sm xl:text-[20px] lg:text-lg  tracking-wide border-b border-gray-400/20 whitespace-nowrap px-5 py-2.5 transition-all ${
                                              isSubItemActive
                                                ? "text-dark-red bg-gray-300/10 font-bold"
                                                : "text-black hover:bg-gray-300/20 hover:text-dark-red"
                                            }`}>
                                            <span
                                              dangerouslySetInnerHTML={{
                                                __html: menuItem.label,
                                              }}></span>
                                          </Link>
                                        );
                                      })}
                                    </div>
                                  )}
                                </div>
                              );
                            })}
                          </div>
                        </div>
                      ) : (
                        /* 2. COMPACT DROPDOWN COLUMNS FOR STANDARD LINKS */
                        <div className="hidden md:block absolute top-full left-0 mt-2 z-50 min-w-[220px] overflow-hidden rounded-b-3xl bg-white border border-gray-400/20 shadow-xl">
                          <div className="flex flex-col w-full">
                            {item.megaMenu.map((column, idx) => (
                              <div key={idx} className="flex flex-col w-full">
                                {column.map((menuItem, index) => {
                                  const isSubItemActive =
                                    currentPath === menuItem.path;
                                  return (
                                    <Link
                                      key={index}
                                      to={menuItem.path}
                                      onClick={() => setActiveMenu(null)}
                                      className={`block font-semibold text-sm xl:text-[20px] lg:text-lg py-2.5 transition-all whitespace-nowrap w-full px-4 ${
                                        isSubItemActive
                                          ? "text-dark-red bg-gray-400/10 font-bold"
                                          : "text-black hover:text-dark-red hover:bg-gray-400/20"
                                      }`}>
                                      <span
                                        dangerouslySetInnerHTML={{
                                          __html: menuItem.label,
                                        }}></span>
                                    </Link>
                                  );
                                })}
                              </div>
                            ))}
                          </div>
                        </div>
                      )}
                    </>
                  )}
                </div>
              );
            })}
          </div>

          <div className="flex items-center gap-3">
            {/* 3. RIGHT SECTION: Language Dropdown */}
            <a
              href={signInUrl}
              target="_blank"
              className="flex items-center justify-center border border-[#6B001A] rounded-3xl px-3 py-1 bg-white border-dark-red text-dark-red xl:px-8 md:py-1 hover:text-white hover:bg-dark-red font-medium xl:text-[20px] lg:text-lg text-sm transition-colors cursor-pointer min-w-[85px] md:min-w-[100px]">
              <span>Sign In</span>
            </a>
            <div className="flex md:hidden justify-end items-center relative">
              <button
                onClick={() => setLangOpen((prev) => !prev)}
                className="flex items-center gap-1 hover:opacity-80 cursor-pointer lg:text-base text-sm font-medium">
                <TbWorld className="text-2xl text-dark-red" />
                {/* <TiArrowSortedDown className="text-xs" /> */}
              </button>

              {langOpen && (
                <div className="absolute right-0 top-full mt-2 bg-white rounded-2xl shadow-xl overflow-hidden z-50 w-28 border border-gray-100">
                  {languages.map((lang) => (
                    <div
                      key={lang.code}
                      className="px-3 py-2 text-sm lg:text-lg text-gray-800 hover:bg-[#6B001A] hover:text-white cursor-pointer transition-colors"
                      onClick={() => {
                        i18n.changeLanguage(lang.code);
                        localStorage.setItem("app_lang", lang.code);
                        setLangOpen(false);
                      }}>
                      {lang.label}
                    </div>
                  ))}
                </div>
              )}
            </div>
            <div
              ref={mobileSearchRef}
              className="lg:hidden flex items-center justify-end">
              {!isSearchOpen ? (
                <button
                  onClick={() => setIsSearchOpen(true)}
                  className="p-1 text-dark-red hover:opacity-80 transition-opacity">
                  <FiSearch className="text-2xl" />
                </button>
              ) : (
                <div className="fixed inset-x-0 top-0 px-4 py-3 w-full  flex items-center z-50">
                  <div className="relative w-full border border-gray-300 rounded-3xl bg-white flex items-center">
                    <input
                      type="text"
                      placeholder="Search..."
                      autoFocus
                      value={searchQuery}
                      onChange={(e) => {
                        setSearchQuery(e.target.value);
                        setIsSearchOpen(true);
                      }}
                      className="w-full rounded-md py-2 px-3 pr-8 text-xs outline-none bg-transparent placeholder:text-gray-400 sm:text-sm md:text-base text-gray-800"
                    />
                    <button
                      onClick={() => {
                        setIsSearchOpen(false);
                        setSearchQuery("");
                      }}
                      className="absolute right-2.5 text-gray-500 hover:text-gray-800">
                      <FaXmark className="text-sm" />
                    </button>
                  </div>
                </div>
              )}

              {/* SEARCH RESULTS DROPDOWN */}
              {isSearchOpen && debouncedQuery.trim().length >= 2 && (
                <div className="fixed inset-x-0 top-[60px] px-4 w-full z-50">
                  <div className="bg-white rounded-3xl shadow-2xl border border-gray-100 overflow-hidden max-h-80 overflow-y-auto w-full">
                    {isSearchLoading ? (
                      <div className="p-4 text-center text-xs text-gray-400">
                        Searching...
                      </div>
                    ) : formattedResults.length > 0 ? (
                      <div className="py-2 divide-y divide-gray-100">
                        {formattedResults.map((item) => {
                          const targetPath = getSearchResultPath(item);
                          const isExternalOrFile =
                            targetPath.startsWith("http");

                          return isExternalOrFile ? (
                            <a
                              key={item.id}
                              href={targetPath}
                              target="_blank"
                              rel="noopener noreferrer"
                              onClick={(e) => {
                                handleResultClick(e);
                                setIsSearchOpen(false);
                              }}
                              className="block px-3 py-2.5 hover:bg-red-50/50 transition-colors text-left">
                              <div className="flex items-center justify-between gap-2">
                                <p className="md:text-base text-sm font-semibold text-gray-800 line-clamp-1">
                                  {item.title}
                                </p>
                                <span className="text-[9px] bg-gray-100 text-gray-600 px-1.5 py-0.5 rounded font-medium shrink-0">
                                  {item.badge}
                                </span>
                              </div>
                              {item.description && (
                                <p className="text-[10px] text-gray-500 line-clamp-1 mt-0.5">
                                  {item.description}
                                </p>
                              )}
                            </a>
                          ) : (
                            <Link
                              key={item.id}
                              to={targetPath}
                              onClick={(e) => {
                                handleResultClick(e);
                                setIsSearchOpen(false);
                              }}
                              className="block px-3 py-2.5 hover:bg-red-50/50 transition-colors text-left">
                              <div className="flex items-center justify-between gap-2">
                                <p className="text-xs font-semibold text-gray-800 line-clamp-1">
                                  {item.title}
                                </p>
                                <span className="text-[9px] bg-red-50 text-dark-red px-1.5 py-0.5 rounded font-medium shrink-0">
                                  {item.badge}
                                </span>
                              </div>
                              {item.description && (
                                <p className="text-[10px] text-gray-500 line-clamp-1 mt-0.5">
                                  {item.description}
                                </p>
                              )}
                            </Link>
                          );
                        })}
                      </div>
                    ) : (
                      <div className="p-4 text-center text-xs text-gray-400">
                        No results found for "{debouncedQuery}"
                      </div>
                    )}
                  </div>
                </div>
              )}
            </div>

            <button
              onClick={() => setMobileMenu(!mobileMenu)}
              className="md:hidden text-xl p-1 text-gray-800">
              {mobileMenu ? <FaXmark /> : <FaBars className="text-dark-red" />}
            </button>
          </div>
        </div>

        {/* MOBILE MENU PANELS */}
        {mobileMenu && (
          <div className="md:hidden bg-[#FFFDF6] border-t border-gray-100 px-4 py-2 space-y-1">
            {navbars.map((item, i) => {
              const hasSubmenu = item.megaMenu && item.megaMenu.length > 0;

              return (
                <div
                  key={i}
                  className="border-b border-gray-100 last:border-none">
                  {!hasSubmenu ? (
                    <Link
                      to={item.path || "/"}
                      onClick={() => {
                        setMobileMenu(false);
                        setActiveMobileMenu(null);
                      }}
                      className="block py-3 font-bold text-[#6B001A] lg:text-base text-sm hover:opacity-80">
                      {item.title}
                    </Link>
                  ) : (
                    <>
                      <div
                        onClick={() =>
                          setActiveMobileMenu(activeMobileMenu === i ? null : i)
                        }
                        className="flex justify-between items-center py-3 font-bold text-[#6B001A] lg:text-base text-sm cursor-pointer">
                        <p>{item.title}</p>
                        {item.icon}
                      </div>

                      {activeMobileMenu === i && item.megaMenu?.length > 0 && (
                        <div className="bg-gray-50/50 rounded-3xl px-3 py-2 mb-2 space-y-3">
                          {item.isCategorized
                            ? item.megaMenu
                                .flatMap((g) => g.links)
                                .map((menu, index) => (
                                  <Link
                                    key={index}
                                    to={menu.path}
                                    onClick={(e) => {
                                      e.stopPropagation();
                                      setMobileMenu(false);
                                      setActiveMobileMenu(null);
                                    }}
                                    className="block lg:text-base md:text-sm text-xs font-medium text-gray-600 hover:text-[#6B001A]">
                                    {menu.label}
                                  </Link>
                                ))
                            : item.megaMenu.flat().map((menu, index) => (
                                <Link
                                  key={index}
                                  to={menu.path}
                                  onClick={(e) => {
                                    e.stopPropagation();
                                    setMobileMenu(false);
                                    setActiveMobileMenu(null);
                                  }}
                                  className="block lg:text-base md:text-sm text-xs font-medium text-gray-600 hover:text-[#6B001A]">
                                  {menu.label}
                                </Link>
                              ))}
                        </div>
                      )}
                    </>
                  )}
                </div>
              );
            })}
          </div>
        )}
      </div>
    </>
  );
};

export default Navbar;
