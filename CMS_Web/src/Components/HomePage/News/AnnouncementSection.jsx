import React from "react";
import RedButton from "../../RedButton";
import { useNavigate } from "react-router-dom";

const announcements = [
  {
    id: 1,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement.png",
  },
  {
    id: 2,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement1.png",
  },
  {
    id: 3,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement2.png",
  },
  {
    id: 4,
    category: "Tax Management",
    title: "Life Tips From Top Ten Adventure Travelers",
    image: "news/announcement3.png",
  },
];

const AnnouncementSection = () => {
  const navigate = useNavigate();
  return (
    <section className="bg-white py-16 px-4">
      <div className="cusContainer mx-auto text-center">
        {/* Header Elements */}
        <h2 className="text-3xl font-extrabold text-gray-900 mb-3 tracking-tight">
          Announcement
        </h2>
        <p className="text-sm text-gray-600 mb-12 max-w-2xl mx-auto font-medium">
          Explore our latest activities, news, and blog articles to stay
          informed and connected.
        </p>

        {/* Dynamic Card Grid Layout */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-12">
          {announcements.map((item) => (
            <div
              key={item.id}
              className="relative group 2xl:h-[500px] xl:h-[420px] h-[350px]  w-full overflow-hidden rounded-sm shadow-md cursor-pointer">
              {/* Card Image Cover background */}
              <img
                src={item.image}
                alt={item.title}
                className="absolute inset-0 w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
              />

              {/* Dark Linear Gradient Overlay for text readability */}
              <div className="absolute inset-0 bg-gradient-to-t from-black/90 via-black/40 to-transparent" />

              {/* Text Context Content Block */}
              <div className="absolute bottom-0 left-0 right-0 p-5 text-left flex flex-col justify-end backdrop-blur-[3px] ">
                <span className="text-[11px] font-medium text-gray-300 uppercase tracking-wider mb-2">
                  {item.category}
                </span>
                <h3 className="text-white font-bold text-[15px] leading-snug mb-4 line-clamp-2">
                  {item.title}
                </h3>

                {/* Embedded individual RedButton */}
                <div>
                  <RedButton
                    text="Read More"
                    className="py-2 px-4 text-[10px] normal-case bg-dark-red group-hover:bg-[#540a1c]"
                  />
                </div>
              </div>
            </div>
          ))}
        </div>

        {/* Section Footer Trigger */}
        <div className="flex justify-center mt-4">
          <RedButton
            text="Explore More"
            className="px-8 py-3.5 text-xs tracking-widest bg-dark-red hover:bg-[#540a1c]"
            onClick={() => navigate("/announcement")}
          />
        </div>
      </div>
    </section>
  );
};

export default AnnouncementSection;
