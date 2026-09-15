import React from "react";
import { FaPhoneAlt, FaEnvelope } from "react-icons/fa";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR } from "../../animation";
import { useNavigate } from "react-router-dom";
import { useDepartments } from "../../Hooks/useDepartment";
import { useTranslation } from "react-i18next";

export default function TemplateNo7() {
  const navigate = useNavigate();
  const { t } = useTranslation();
  const { data: departmentResponse, isLoading, isError } = useDepartments();
  const departments = departmentResponse?.data || [];
  const primaryContact =
    departments.find(
      (dept) =>
        dept.name?.toLowerCase().includes("customer service") ||
        dept.name?.toLowerCase().includes("support"),
    ) || departments[0];

  // Extract phone and email values with safe fallbacks
  const rawPhone = primaryContact?.support_hotline || "+49 176 123 456";
  const rawEmail = primaryContact?.support_email || "helpdesk@mobmyanmar.com";
  const departmentName = primaryContact?.name || "Customer Service";

  // Format clean tel link by removing spaces, brackets, etc.
  const cleanPhone = rawPhone.replace(/[^0-9+]/g, "");

  return (
    <section className="w-full py-16 bg-nude px-4 md:px-8">
      <div className="cusContainer mx-auto">
        {/* Maroon Floating Container */}
        <motion.div className="bg-[#6B0012] rounded-3xl px-6 py-5 md:px-10 md:py-6 flex flex-col md:flex-row items-center  md:justify-between gap-6 md:gap-4 shadow-lg overflow-hidden">
          {/* Left Text Column */}
          <motion.div
            variants={fadeInFL(0.5)}
            initial="hidden"
            whileInView="show"
            className="text-center md:text-left space-y-2">
            <h3 className="text-white font-bold text-lg md:text-xl tracking-tight">
              {t("templateNo7.title")}
            </h3>
            <p className="text-white/70 text-xs md:text-sm mt-0.5">
              {t("templateNo7.subtitle")}
            </p>
          </motion.div>

          {/* Right Content Group: Contacts & CTA */}
          <div className="flex flex-col sm:flex-row items-center gap-6 md:gap-8 lg:gap-12 w-full md:w-auto justify-center md:justify-end">
            {isLoading ? (
              <div className="text-white/70 text-xs py-2">
                Loading support info...
              </div>
            ) : isError ? (
              <div className="text-white/70 text-xs py-2">
                Support hotline currently unavailable
              </div>
            ) : (
              <>
                {/* Phone Support Link */}
                <motion.a
                  href={`tel:${cleanPhone}`}
                  variants={fadeInFR(0.5)}
                  initial="hidden"
                  whileInView="show"
                  className="flex items-center space-x-3 text-left group hover:opacity-90 transition-opacity">
                  <div className="w-9 h-9 rounded-full bg-white/10 flex items-center justify-center text-white text-sm md:text-base group-hover:bg-white/20 transition-colors">
                    <FaPhoneAlt />
                  </div>
                  <div>
                    <p className="text-white font-semibold text-xs md:text-sm tracking-wide group-hover:underline">
                      {rawPhone}
                    </p>
                    <p className="text-white/60 text-xs">{departmentName}</p>
                  </div>
                </motion.a>

                {/* Email Support Link */}
                <motion.a
                  href={`mailto:${rawEmail}`}
                  variants={fadeInFR(0.6)}
                  initial="hidden"
                  whileInView="show"
                  className="flex items-center space-x-3 text-left group hover:opacity-90 transition-opacity">
                  <div className="w-9 h-9 rounded-full bg-white/10 flex items-center justify-center text-white text-sm md:text-base group-hover:bg-white/20 transition-colors">
                    <FaEnvelope />
                  </div>
                  <div>
                    <p className="text-white font-semibold text-xs md:text-sm tracking-wide group-hover:underline">
                      {rawEmail}
                    </p>
                    <p className="text-white/60 text-xs">Support Email</p>
                  </div>
                </motion.a>
              </>
            )}

            {/* Contact Us CTA Button */}
            <motion.button
              variants={fadeInFR(0.5)}
              initial="hidden"
              whileInView="show"
              onClick={() => navigate("/contact")}
              className="bg-[#FFD13B] hover:bg-[#e5bc35] font-bold text-xs px-5 py-2.5 rounded-3xl cursor-pointer transition-colors duration-150 shadow-sm whitespace-nowrap text-gray-900">
              {t("templateNo7.contactUs")}
            </motion.button>
          </div>
        </motion.div>
      </div>
    </section>
  );
}
