import React, { useMemo } from "react";
import { Link } from "react-router-dom";
import {
  FaFacebookF,
  FaLinkedinIn,
  FaMapMarkerAlt,
  FaPhoneAlt,
  FaEnvelope,
} from "react-icons/fa";
import { FaTiktok, FaYoutube } from "react-icons/fa6";
import { motion } from "framer-motion";
import { fadeUp } from "../animation";
import { useTranslation } from "react-i18next";
import { usefooterItems } from "../Hooks/useFooterMenu";
import { useHeadOffice } from "../Hooks/useHeadOffice";
import Loading from "../Loading";
import { config } from "../../env.config";

const socialMediaUrls = config.VITE_SOCIAL_MEDIA_URLS || {};
export default function Footer() {
  const { t } = useTranslation();
  const { data: rawMenus = [], isLoading: isMenuLoading } = usefooterItems();
  const { data: headOffice, isLoading: isHeadOfficeLoading } = useHeadOffice();
  // console.log(headOffice, "contact us");

  const footerMenus = useMemo(() => {
    return rawMenus.map((parentMenu) => {
      const footerChildren =
        parentMenu.menu_items?.filter(
          (item) =>
            item.is_show_on_footer === 1 || parentMenu.is_show_on_footer === 1,
        ) || [];

      return {
        ...parentMenu,
        menu_items: footerChildren,
      };
    });
  }, [rawMenus]);

  // Extract raw contact data
  const rawPhone =
    headOffice?.phone_numbers || headOffice?.department?.extension_phone || "";
  const rawEmail = headOffice?.department?.email || "info@mobbank.com.mm";

  // Clean primary phone number for tel: links
  const getPrimaryPhoneLink = (phoneStr) => {
    if (!phoneStr) return null;
    const firstNum = phoneStr.split(/[,/]/)[0].trim();
    const cleanNum = firstNum.replace(/[^0-9+]/g, "");
    return cleanNum ? `tel:${cleanNum}` : null;
  };

  const phoneLink = getPrimaryPhoneLink(rawPhone);
  const isValidEmail = rawEmail && rawEmail.includes("@");
  // console.log(footerMenus, "footer");

  const getContactIcon = (title = "", url = "") => {
    const content = `${title} ${url}`.toLowerCase();

    // Check for email
    if (content.includes("@")) {
      return <FaEnvelope className="flex-shrink-0 text-white/80 mt-1" />;
    }
    // Check if string contains numbers/phone patterns
    const hasPhoneNumber = /\d+/.test(title);
    if (hasPhoneNumber) {
      return <FaPhoneAlt className="flex-shrink-0 text-white/80 mt-1" />;
    }

    return null;
  };

  return (
    <footer className="w-full bg-dark-red pt-8 overflow-hidden">
      {/* Main Grid Container */}
      <div className="cusContainer mx-auto px-4 sm:px-8 lg:px-0 py-12 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-12 gap-8 lg:gap-6 text-white text-center lg:text-left">
        {/* Column 1: Logo & Social Media */}
        <div className="lg:col-span-3 flex flex-col justify-between items-center lg:items-start space-y-6">
          <div className="flex flex-col items-center lg:items-start">
            <motion.div
              variants={fadeUp(0.5)}
              initial="hidden"
              whileInView="show"
              className="flex items-center space-x-3">
              <img
                src="/newFooterLogo.png"
                alt="MOB Logo"
                className="max-w-[160px] lg:max-w-[180px]"
              />
            </motion.div>

            {/* <motion.p
              variants={fadeUp(0.6)}
              initial="hidden"
              whileInView="show"
              className="text-sm lg:text-base uppercase font-medium opacity-90 leading-relaxed max-w-sm">
              Myanmar Oriental Bank
            </motion.p> */}
            {/* Social Icons - Centered on Mobile */}
            <hr className="border-gray-300/20 my-6 w-4/5 lg:max-w-[80%]" />
            <motion.div className="flex justify-center lg:justify-start space-x-4 text-lg lg:text-xl pt-2">
              {socialMediaUrls.facebook && (
                <motion.a
                  target="_blank"
                  rel="noreferrer"
                  href={socialMediaUrls.facebook}
                  variants={fadeUp(0.5)}
                  initial="hidden"
                  whileInView="show"
                  className="hover:opacity-70 transition-opacity">
                  <FaFacebookF />
                </motion.a>
              )}
              {socialMediaUrls.linkIn && (
                <motion.a
                  target="_blank"
                  rel="noreferrer"
                  href={socialMediaUrls.linkIn}
                  variants={fadeUp(0.6)}
                  initial="hidden"
                  whileInView="show"
                  className="hover:opacity-70 transition-opacity">
                  <FaLinkedinIn />
                </motion.a>
              )}
              {socialMediaUrls.tiktok && (
                <motion.a
                  target="_blank"
                  rel="noreferrer"
                  href={socialMediaUrls.tiktok}
                  variants={fadeUp(0.7)}
                  initial="hidden"
                  whileInView="show"
                  className="hover:opacity-70 transition-opacity">
                  <FaTiktok />
                </motion.a>
              )}
              {socialMediaUrls.youtube && (
                <motion.a
                  target="_blank"
                  rel="noreferrer"
                  href={socialMediaUrls.youtube}
                  variants={fadeUp(0.8)}
                  initial="hidden"
                  whileInView="show"
                  className="hover:opacity-70 transition-opacity">
                  <FaYoutube />
                </motion.a>
              )}
            </motion.div>
          </div>
        </div>

        {/* Column 2: Navigation Menus - Centered Grid Items on Mobile */}
        <div className="lg:col-span-6 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-2  gap-5 items-start justify-items-center lg:justify-items-start">
          {isMenuLoading ? (
            <div className="col-span-full py-4">
              <Loading />
            </div>
          ) : (
            footerMenus.map((menu, menuIdx) => (
              <div
                key={menu.id || menuIdx}
                className="flex flex-col items-center lg:items-start text-center lg:text-left">
                <motion.h3
                  variants={fadeUp(0.5)}
                  initial="hidden"
                  whileInView="show"
                  className="font-bold text-sm lg:text-lg uppercase tracking-wider mb-3 text-white">
                  {menu.name}
                </motion.h3>
                <motion.ul
                  variants={fadeUp(0.6)}
                  initial="hidden"
                  whileInView="show"
                  className="space-y-2 text-sm lg:text-base opacity-90">
                  {menu.menu_items.map((item, itemIdx) => {
                    const icon = getContactIcon(item.title, item.route_url);

                    // 1. MUST EXPLICITLY RETURN JSX INSIDE { ... }
                    return (
                      <li key={item.id || itemIdx}>
                        <div className="flex flex-col sm:flex-row items-center lg:items-start justify-center  lg:justify-start gap-1 sm:gap-2">
                          {/* 2. RENDER THE DYNAMIC ICON DIRECTLY */}
                          {icon ? (
                            icon
                          ) : item.icon_class_name ? (
                            <img
                              src={item.icon_class_name}
                              alt="icon"
                              className="w-3.5 h-3.5 flex-shrink-0"
                            />
                          ) : null}

                          <Link
                            to={item.route_url || "#"}
                            className="hover:underline transition-all block break-all">
                            {item.title}
                          </Link>
                        </div>
                      </li>
                    );
                  })}
                </motion.ul>
              </div>
            ))
          )}
        </div>

        {/* Column 3: Contact Us - Icons & Text Stacked & Centered on Mobile */}
        <div className="lg:col-span-3 space-y-4 text-sm lg:text-lg font-medium flex flex-col items-center lg:items-start">
          <motion.h3
            variants={fadeUp(0.5)}
            initial="hidden"
            whileInView="show"
            className="font-bold uppercase tracking-wider mb-3 text-white">
            {t("templateNo7.contactUs")}
          </motion.h3>

          {/* Address */}
          <motion.div
            variants={fadeUp(0.6)}
            initial="hidden"
            whileInView="show"
            className="flex flex-col sm:flex-row items-center lg:items-start space-y-1 sm:space-y-0 sm:space-x-3">
            <FaMapMarkerAlt className="mt-0.5 flex-shrink-0 text-white/80" />
            <p className="">
              {isHeadOfficeLoading
                ? "Loading head office address..."
                : headOffice?.address
                  ? `${headOffice.address}`
                  : "No.(166/168), Pansodan Street Kyauktada Township, Yangon."}
            </p>
          </motion.div>

          {/* Phone */}
          <motion.div
            variants={fadeUp(0.7)}
            initial="hidden"
            whileInView="show"
            className="flex flex-col sm:flex-row items-center space-y-1 sm:space-y-0 sm:space-x-3">
            <FaPhoneAlt className="flex-shrink-0 text-white/80" />
            {isHeadOfficeLoading ? (
              <p className="opacity-90">Loading phone...</p>
            ) : phoneLink ? (
              <a href={phoneLink} className="">
                {rawPhone}
              </a>
            ) : (
              <p className="opacity-90 break-all">{rawPhone || "N/A"}</p>
            )}
          </motion.div>

          {/* Email */}
          <motion.div
            variants={fadeUp(0.8)}
            initial="hidden"
            whileInView="show"
            className="flex flex-col sm:flex-row items-center space-y-1 sm:space-y-0 sm:space-x-3">
            <FaEnvelope className="flex-shrink-0 text-white/80" />
            {isHeadOfficeLoading ? (
              <p className="opacity-90">Loading email...</p>
            ) : isValidEmail ? (
              <a href={`mailto:${rawEmail}`} className="">
                {rawEmail}
              </a>
            ) : (
              <p className="opacity-90 break-all">{rawEmail || "N/A"}</p>
            )}
          </motion.div>
        </div>
      </div>
      {/* Maroon Slogan Bar */}
      <div className="w-full text-center py-3.5 bg-[#6B0012]">
        <p className="text-white text-[10px] sm:text-[11px] font-bold tracking-widest uppercase">
          Always With You!
        </p>
      </div>

      {/* Black Bottom Bar */}
      <div className="w-full bg-[#222222] text-center py-3 border-t border-zinc-800">
        <p className="text-zinc-400 text-[10px] tracking-wide px-4">
          Copyright © MOB Bank Myanmar Co.,Ltd. All Rights Reserved
        </p>
      </div>
    </footer>
  );
}
