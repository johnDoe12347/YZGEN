import React from "react";
import { motion } from "framer-motion";
import { useNavigate } from "react-router-dom";
import { fadeIn } from "../animation";
import { useTemplateApi2 } from "../Hooks/useTemplateApi2";

export default function BankServicesRow() {
  const navigate = useNavigate(); 
  const { data: template2Data, isLoading, error } = useTemplateApi2(2);

  if (isLoading) return <div>Loading layout...</div>;
  if (error) return <div>Error loading data...</div>;
  if (!template2Data?.data)
    return <div>No home page content published yet.</div>;

  const services = template2Data.data.map((service, i) => {
    return {
      name: service.title,
      icon:
        service.featured_desktop_image_left ||
        service.featured_mobile_image_left,
      delay: 0.3 + i * 0.1,
      path: service.route_url || `/${service.slug}`,
      id: service.id,
    };
  });

  return (
    <div className="bg-nude py-5 xl:-mt-8 md:-mt-0 mt-2">
      <div className="cusContainer mx-auto grid xl:grid-cols-5 lg:grid-cols-3 sm:grid-cols-2 grid-cols-1 gap-10 lg:gap-10 lg:px-40 px-20">
        {services.map((service, index) => (
          <motion.div
            variants={fadeIn(service.delay)}
            initial="hidden"
            whileInView="show"
            exit="exit"
            key={service.id || index}
            onClick={() => {
              if (service.path && service.path !== "-") {
                navigate(service.path);
              }
            }}
            className="bg-dark-red py-2 flex flex-col items-center justify-center text-center shadow-xl transition-all duration-300 hover:-translate-y-1 cursor-pointer select-none rounded-tl-[35px] rounded-br-[35px] border-b-2 hover:border-dark-red border-slate-100 hover:bg-white hover:text-black text-white">
            <div className="h-15 w-15 flex items-center justify-center">
              <img
                src={service.icon}
                alt={service.name}
                className="max-h-full max-w-full object-contain"
                onError={(e) => {
                  e.target.src = "https://placehold.co/60x60?text=Icon";
                }}
              />
            </div>

            <span className="font-bold py-4 leading-tight tracking-tight">
              {service.name}
            </span>
          </motion.div>
        ))}
      </div>
    </div>
  );
}
