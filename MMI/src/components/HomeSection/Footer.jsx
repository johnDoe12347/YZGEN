import React from "react";

import {
  FaFacebookF,
  FaInstagram,
  FaLinkedinIn,
  FaTiktok,
  FaYoutube,
} from "react-icons/fa";
import IconComponent from "../IconComponent";
import { fadeInFL, fadeInFR, fadeUp } from "../../animations";
import { motion } from "framer-motion";
import Container from "../../shared/Container";
import { Link, useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import "./../../i18n";
import { Instagram, Send, Twitter, Youtube, YoutubeIcon } from "lucide-react";
import { FaFacebook } from "react-icons/fa";
import { FaXTwitter } from "react-icons/fa6";

const Footer = () => {
  const { t, i18n } = useTranslation();
  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng);
  };
  const navigate = useNavigate();
  const termsAndConditionsUrl = import.meta.env.VITE_TERMS_CONDITIONS_URL;
  const pravicyAndPolicyUrl = import.meta.env.VITE_PRIVACY_POLICY_URL;
  const complianceUrl = import.meta.env.VITE_COMPLIANCE_URL;
  return (
    <>
      <div className="w-full bg-gradient-to-b from-purple-200 to-purple-300  py-10">
        <Container className="px-5 py-10 cusContainer mx-auto">
          <motion.div
            variants={fadeUp(0.3)}
            initial="hidden"
            whileInView="show"
            className="flex flex-col lg:flex-row lg:justify-between gap-10">
            {/* LEFT */}
            <div className="text-center lg:text-left w-full lg:w-auto">
              {/* <img
                src="/footerLogo.svg"
                alt="logoImg"
                className="w-[128px] mx-auto lg:mx-0"
              /> */}
              <Link
                to="/"
                className="inline-block cursor-pointer pl-2 lg:pl-0"
                aria-label="Go to homepage">
                <img
                  src="/LogowithText.svg"
                  alt="Company Logo"
                  className="h-16"
                />
              </Link>

              <motion.p
                variants={fadeUp(0.3)}
                initial="hidden"
                whileInView="show"
                className="text-lg text-white mt-5">
                Smart banking for a smarter life. Manage your money with
                confidence.
              </motion.p>

              <div className="mt-5 flex justify-center lg:justify-start gap-3">
                <p className="text-lg text-white">Follow us:</p>
                <IconComponent
                  icon={FaLinkedinIn}
                  delay={0.3}
                  to="https://www.linkedin.com/company/mminvestcoltd"
                />
                <IconComponent
                  icon={FaFacebook}
                  delay={0.2}
                  to="https://www.facebook.com/zapppartner"
                />
                <IconComponent
                  icon={FaYoutube}
                  delay={0.3}
                  to="https://www.youtube.com/@mmi.ZappOfficial"
                />
                <IconComponent
                  icon={FaTiktok}
                  delay={0.3}
                  to="https://www.tiktok.com/@mminvest31821"
                />
              </div>
            </div>

            {/* MIDDLE */}
            <div className="flex flex-col sm:flex-row sm:justify-between gap-10 lg:w-auto text-center lg:text-left">
              {/* Company Links */}
              <div>
                <motion.p className="text-xl font-semibold text-white">
                  Products
                </motion.p>

                <motion.ul className="text-lg space-y-2 pt-2 text-slate-100">
                  <li>
                    <Link to="/zapp-partner" className="hover:text-white">
                      Zapp Partner
                    </Link>
                  </li>
                  <li>
                    <Link to="/zapp-cashier" className="hover:text-white">
                      Zapp Cashier
                    </Link>
                  </li>
                  <li>
                    <Link to="/mmi-pos-solution" className="hover:text-white">
                      Zapp POS
                    </Link>
                  </li>
                </motion.ul>
              </div>

              {/* Support Links */}
              <div>
                <motion.p className="text-xl font-semibold text-white">
                  Company
                </motion.p>

                <motion.ul className="text-lg space-y-2 pt-2 text-slate-100">
                  <li>
                    <Link to="/about-us">About Us</Link>
                  </li>
                  <li>
                    <Link to="/vacancy">Career</Link>
                  </li>
                </motion.ul>
              </div>
              <div>
                <motion.p className="text-xl font-semibold text-white">
                  Legal
                </motion.p>

                <motion.ul className="text-lg space-y-2 pt-2 text-slate-100">
                  <li>
                    <a href={termsAndConditionsUrl} target="_blank">
                      Terms & Conditions
                    </a>
                  </li>
                  <li>
                    <a href={pravicyAndPolicyUrl} target="_blank">
                      Privacy Policy
                    </a>
                  </li>
                  <li>
                    <a href={complianceUrl} target="_blank">
                      Compliance
                    </a>
                  </li>
                </motion.ul>
              </div>
              <div>
                <motion.p className="text-xl font-semibold text-white">
                  Support
                </motion.p>

                <motion.ul className="text-lg space-y-2 pt-2 text-slate-100">
                  <li>
                    <a href="/contact-us">Help Center</a>
                  </li>
                  <li>
                    <a href="/contact-us">Contact Us</a>
                  </li>
                </motion.ul>
              </div>
            </div>
          </motion.div>
        </Container>
        <div className="border border-t border-slate-100/40"></div>
        <p className="text-center text-white pt-6">
          © 2026 MMInvest. All rights reserved.
        </p>
      </div>
    </>
  );
};

export default Footer;
