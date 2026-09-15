import React, { useEffect } from "react";
import { motion, AnimatePresence } from "framer-motion";

export default function ProfileModal({ isOpen, onClose, member }) {
  // Prevent background scrolling when modal is open
  useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = "hidden";
    } else {
      document.body.style.overflow = "unset";
    }
    return () => {
      document.body.style.overflow = "unset";
    };
  }, [isOpen]);

  if (!isOpen || !member) return null;

  return (
    <AnimatePresence>
      <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
        {/* Backdrop overlay */}
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          onClick={onClose}
          className="absolute inset-0 bg-black/40 backdrop-blur-sm"
        />

        {/* Modal content box */}
        <motion.div
          initial={{ opacity: 0, scale: 0.95, y: 20 }}
          animate={{ opacity: 1, scale: 1, y: 0 }}
          exit={{ opacity: 0, scale: 0.95, y: 20 }}
          transition={{ type: "spring", duration: 0.4 }}
          className="relative bg-white w-full max-w-3xl rounded-2xl shadow-xl overflow-hidden p-6 md:p-8 z-10 flex flex-col gap-6">
          {/* Top Header Card Container */}
          <div className="border border-zinc-100 rounded-2xl p-4 md:p-5 flex flex-col sm:flex-row gap-6 items-center sm:items-start text-center sm:text-left">
            {/* Profile Image Wrapper */}
            <div className="w-44 h-44 sm:w-48 sm:h-44 shrink-0 rounded-xl overflow-hidden bg-zinc-100">
              <img
                src={member.image || "/fallback-avatar.jpg"}
                alt={member.name}
                className="w-full h-full object-cover"
              />
            </div>

            {/* Profile Title Block */}
            <div className="flex flex-col justify-center h-full pt-2">
              <div className="flex justify-center sm:justify-start mb-2">
                <img
                  src="/footerLogo.svg"
                  alt="Myanmar Oriental Bank Logo"
                  className="h-5 object-contain"
                />
              </div>
              <h2 className="text-2xl md:text-3xl font-extrabold text-zinc-800 tracking-tight">
                {member.name}
              </h2>
              <p className="text-xl font-bold text-zinc-700 mt-1">
                {member.role}
              </p>
            </div>
          </div>

          {/* Description Content Block */}
          <div className="text-zinc-600 text-sm md:text-base leading-relaxed font-normal max-h-[250px] overflow-y-auto pr-2 custom-scrollbar">
            <p>{member.description}</p>
          </div>

          {/* Actions Footer */}
          <div className="flex justify-end pt-2 border-t border-zinc-50">
            <button
              onClick={onClose}
              className="bg-dark-red hover:bg-[#6B0012] cursor-pointer text-white text-xs font-semibold tracking-wide py-2.5 px-6 rounded-3xl transition-all duration-200 active:scale-95">
              Close
            </button>
          </div>
        </motion.div>
      </div>
    </AnimatePresence>
  );
}
