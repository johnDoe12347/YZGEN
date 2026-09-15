import { div, img } from "framer-motion/client";
import React from "react";
import MiniCard from "../../shared/MiniCard";
import { useAboutData } from "../../store/useAboutData";
import { icons } from "lucide-react";
const cardItems = [
  {
    icon: "/AboutUsPageImg/integrity.svg",
    title: "Integrity",
    text: "We build trust by being transparent and ethical in everything we do.",
  },
  {
    icon: "/AboutUsPageImg/collaboration.svg",
    title: "Collaboration",
    text: "We believe in working closely with our clients and partners for mutual success.",
  },
  {
    icon: "/AboutUsPageImg/innovation.svg",
    title: "Innovation",
    text: "We continuously improve our products and services to stay ahead in the digital era.",
  },
];
const imgs = [
  "/AboutUsPageImg/integrity.svg",
  "/AboutUsPageImg/collaboration.svg",
  "/AboutUsPageImg/innovation.svg",
];
const Collaboration = () => {
  const integrityItems = useAboutData((state) => state.integrityContent);
  return (
    <>
      <div className="grid md:grid-cols-2 mx-auto px-25 grid-cols-1 lg:grid-cols-3 cusContainer  gap-10 py-16 ">
        {integrityItems.map((item, index) => (
          <MiniCard
            delay={0.1 * index}
            key={index}
            icon={item.icon}
            title={item.title}
            text={item.text}
            index={index}
            icons={imgs}
          />
        ))}
      </div>
    </>
  );
};

export default Collaboration;
