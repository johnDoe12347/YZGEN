import React from "react";
import { FaArrowRight } from "react-icons/fa";
import RedButton from "../RedButton";
import Card from "../shares/Card";

export default function TemplateNo12({ blockDataArray = [] }) {
  const deals = Array(4).fill({
    image: "homeImg/dealImg.png",
    title: "How To Start Using MOB",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration in some form, by injected humour, or randomised words",
    expiry: "Expires On 02/01/2027",
  });
  const hasRealData = blockDataArray && blockDataArray.length > 0;
  const displayItems = hasRealData
    ? blockDataArray.slice(-3).map((block) => ({
        id: block.id,
        image:
          block.featured_desktop_image_left ||
          block.featured_desktop_image_right ||
          "/homeImg/dealImg.png",
        title: block.title,
        description: block.short_description,
        expiry: block.expiry,
        slug: `/detail/${block.id}`,
        rawData: block,
      }))
    : deals;
  return (
    <section className="w-full bg-nude py-16 px-4 md:px-8 mt-10">
      <div className="cusContainer mx-auto text-center">
        {/* <h2 className="text-[#2D2D2D] text-3xl md:text-4xl font-extrabold tracking-tight mb-3">
          Banking News
        </h2>
        <p className="text-[#666666] text-sm md:text-base font-medium max-w-xl mx-auto mb-12">
          Explore our latest activities, news, and blog articles to stay
          informed and connected.
        </p> */}

        {/* Card Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6 mb-12 text-left">
          {displayItems.map((deal, index) => (
            <div key={index}>
              <Card
                title={deal.title}
                image={deal.image}
                description={deal.description}
                expiry={deal.expiry}
                link={deal.slug}
                state={deal.rawData}
              />
            </div>
          ))}
        </div>

        {/* View All Button */}
        <RedButton
          text="Explore More"
          route={blockDataArray[0].category.show_more_label}
        />
      </div>
    </section>
  );
}
