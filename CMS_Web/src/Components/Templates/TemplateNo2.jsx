import React, { useState } from "react";
import { motion } from "framer-motion";
import { useNavigate } from "react-router-dom";
import { fadeIn } from "../../animation";
import { FaArrowRightLong } from "react-icons/fa6";

export default function TemplateNo2({ blockDataArray = [] }) {
  // Track hover state for each card by index
  const [hoveredIndex, setHoveredIndex] = useState(null);
  const navigate = useNavigate();

  const services = blockDataArray.map((service, i) => {
    return {
      name: service.title,
      icon:
        service.featured_desktop_image_left ||
        service.featured_mobile_image_left,
      hoverIcon:
        service.featured_desktop_image_right ||
        service.featured_mobile_image_right,
      delay: 0.3 + i * 0.1,
      path: service.route_url || `/${service.slug}`,
      id: service.id,
      rawData: service,
    };
  });

  return (
    <div className="bg-nude py-15 px-4 lg:px-0 ">
      <div className="cusContainer mx-auto flex justify-between items-center ">
        <div className="grid md:grid-cols-3 mx-auto grid-cols-2 lg:grid-cols-6 gap-10">
          <div className=" flex justify-center items-center">
            <p className="text-3xl font-bold text-dark-red">
              MOB Bank <br /> Services
            </p>
            <FaArrowRightLong className="text-3xl 2xl:ml-5 ml-0 text-dark-red" />
          </div>
          {services.map((service, index) => {
            // Determine active icon based on hover state
            const currentIcon =
              hoveredIndex === index && service.hoverIcon
                ? service.hoverIcon
                : service.icon;

            return (
              <motion.div
                variants={fadeIn(service.delay)}
                initial="hidden"
                whileInView="show"
                exit="exit"
                key={service.id || index}
                onMouseEnter={() => setHoveredIndex(index)}
                onMouseLeave={() => setHoveredIndex(null)}
                onClick={() => {
                  if (service.path && service.path !== "-") {
                    navigate(service.path, {
                      state: {
                        serviceData: service.rawData,
                        menuItemId:
                          service.rawData.menu_item_id || service.rawData.id,
                      },
                    });
                  }
                }}
                className="bg-dark-red py-5 flex flex-col items-center justify-center text-center shadow-xl transition-all duration-300 hover:-translate-y-1 cursor-pointer select-none rounded-3xl border-b-2 hover:border-dark-red border-slate-100 hover:bg-white hover:text-black text-white xl:w-[180px] 2xl:w-[200px] lg:w-[150px] group">
                <div className="h-15 w-15 flex items-center justify-center">
                  <img
                    src={currentIcon}
                    alt={service.name}
                    className="max-h-full max-w-full object-contain"
                    onError={(e) => {
                      e.target.src = "https://placehold.co/60x60?text=Icon";
                    }}
                  />
                </div>

                <span
                  className="pt-1 leading-tight lg:text-[20px] text-base tracking-tight group-hover:text-dark-red"
                  dangerouslySetInnerHTML={{ __html: service.name }}></span>
              </motion.div>
            );
          })}
        </div>
      </div>
    </div>
  );
}
